using ImageMagick;
using System.Buffers.Binary;
using System.Diagnostics;

namespace RecipeBook.LinuxImageSpike;

internal static class ImageChecks
{
  public const long MaxInputBytes = 20_000_000;

  private const ulong MaxPixels = 16_000_000;
  private const uint FullSizeEdge = 1920;
  private const uint ThumbnailEdge = 400;
  private const uint WebPQuality = 80;
  private const int MeasurementRuns = 4;

  public static void Verify(string directory)
  {
    CheckConversion(directory, "pattern.jpg", MagickFormat.Jpeg, rotate: true);
    CheckConversion(directory, "pattern.png", MagickFormat.Png, rotate: false);
    CheckConversion(directory, "pattern.webp", MagickFormat.WebP, rotate: false);
    CheckConversion(directory, "pattern.heic", MagickFormat.Heic, rotate: true);
    CheckSmallImage(directory);

    CheckRejection<MagickPolicyErrorException>(directory, "gif-disguised-as-jpeg.jpg");
    CheckRejection<MagickCorruptImageErrorException>(directory, "truncated.png");
    CheckRejection<InvalidDataException>(directory, "empty.jpg", "Input byte limit.");
    CheckRejection<InvalidDataException>(directory, "too-many-bytes.png", "Input byte limit.");
    CheckRejection<InvalidDataException>(directory, "too-many-pixels.png", "Input pixel limit.");
    CheckRejection<MagickCoderErrorException>(directory, "too-wide.png");
  }

  public static void Measure(string directory, string fixture)
  {
    var file = new FileInfo(Path.Combine(directory, fixture));
    using var process = Process.GetCurrentProcess();
    Console.WriteLine($"{fixture}: input {file.Length} B, initial RSS {process.WorkingSet64 / 1024} KiB");

    for (var run = 1; run <= MeasurementRuns; run++)
    {
      var cpuBefore = process.TotalProcessorTime;
      var start = Stopwatch.GetTimestamp();
      var output = ConvertToWebP(file.FullName);
      var elapsed = Stopwatch.GetElapsedTime(start);
      process.Refresh();
      var cpu = process.TotalProcessorTime - cpuBefore;
      Console.WriteLine(
        $"  run {run}: {elapsed.TotalMilliseconds:F1} ms wall, {cpu.TotalMilliseconds:F1} ms CPU, " +
        $"peak RSS {process.PeakWorkingSet64 / 1024} KiB, {output.Full.Length}/{output.Thumbnail.Length} B");
    }
  }

  private static (byte[] Full, byte[] Thumbnail) ConvertToWebP(string path)
  {
    using var input = File.OpenRead(path);
    if (input.Length is 0 or > MaxInputBytes)
    {
      throw new InvalidDataException("Input byte limit.");
    }

    var info = new MagickImageInfo(input);
    if (info.Format is not (MagickFormat.Jpeg or MagickFormat.Png or MagickFormat.WebP or MagickFormat.Heic))
    {
      throw new InvalidDataException("Unsupported image format.");
    }

    if ((ulong)info.Width * info.Height > MaxPixels)
    {
      throw new InvalidDataException("Input pixel limit.");
    }

    input.Position = 0;
    using var image = new MagickImage(input);
    image.AutoOrient();
    image.Strip();
    image.Quality = WebPQuality;

    // Both variants use the oriented source so the thumbnail is resampled only once.
    using var thumbnail = image.Clone();
    thumbnail.Resize(new MagickGeometry(ThumbnailEdge, ThumbnailEdge) { Greater = true, });
    image.Resize(new MagickGeometry(FullSizeEdge, FullSizeEdge) { Greater = true, });
    return (image.ToByteArray(MagickFormat.WebP), thumbnail.ToByteArray(MagickFormat.WebP));
  }

  private static void CheckConversion(string directory, string name, MagickFormat format, bool rotate)
  {
    // Arrange
    var path = Path.Combine(directory, name);
    using (var original = new MagickImage(path))
    {
      Require(original.Format == format, $"{name}: expected {format}, got {original.Format}.");
      Require(original.Width * original.Height == SyntheticFixtures.Width * SyntheticFixtures.Height, $"{name}: wrong input size.");
      var exif = original.GetExifProfile();
      Require(exif is not null &&
        exif.GetValue(ExifTag.ImageDescription) is not null &&
        exif.GetValue(ExifTag.GPSLatitude) is not null &&
        exif.GetValue(ExifTag.GPSLongitude) is not null,
        $"{name}: fixture must contain EXIF description and GPS fields.");
    }

    // Act
    var output = ConvertToWebP(path);

    // Assert
    var colors = rotate
      ? new[] { MagickColors.Blue, MagickColors.Red, MagickColors.Yellow, MagickColors.Lime, }
      : new[] { MagickColors.Red, MagickColors.Lime, MagickColors.Blue, MagickColors.Yellow, };
    CheckOutput(output.Full, rotate ? 1440u : 1920u, rotate ? 1920u : 1440u, colors);
    CheckOutput(output.Thumbnail, rotate ? 300u : 400u, rotate ? 400u : 300u, colors);
    Console.WriteLine($"PASS {name}: WebP dimensions, quadrant orientation and metadata removal.");
  }

  private static void CheckSmallImage(string directory)
  {
    // Arrange
    var path = Path.Combine(directory, "small.png");

    // Act
    var output = ConvertToWebP(path);

    // Assert
    var colors = new[] { MagickColors.Red, MagickColors.Lime, MagickColors.Blue, MagickColors.Yellow, };
    CheckOutput(output.Full, 128, 96, colors);
    CheckOutput(output.Thumbnail, 128, 96, colors);
    Console.WriteLine("PASS small.png: both WebP variants preserve the original dimensions.");
  }

  private static void CheckRejection<TException>(string directory, string name, string? message = null)
    where TException : Exception
  {
    // Arrange
    var path = Path.Combine(directory, name);

    // Act
    try
    {
      ConvertToWebP(path);
    }
    // Assert
    catch (TException exception) when (message is null || message == exception.Message)
    {
      Console.WriteLine($"PASS {name}: rejected ({exception.GetType().Name}).");
      return;
    }

    throw new InvalidOperationException($"{name}: unexpectedly accepted.");
  }

  private static void CheckOutput(byte[] data, uint width, uint height, IMagickColor<byte>[] expectedColors)
  {
    using var image = new MagickImage(data);
    Require(image.Format == MagickFormat.WebP && image.Width == width && image.Height == height,
      $"Expected {width}x{height} WebP, got {image.Width}x{image.Height} {image.Format}.");
    Require(!image.ProfileNames.Any(), "WebP output still has a metadata profile.");
    CheckWebPChunks(data);

    using var pixels = image.GetPixels();
    for (var quadrant = 0; quadrant < expectedColors.Length; quadrant++)
    {
      var x = (int)width * (1 + 2 * (quadrant % 2)) / 4;
      var y = (int)height * (1 + 2 * (quadrant / 2)) / 4;
      var color = pixels.GetPixel(x, y).ToColor();
      var expected = expectedColors[quadrant];
      Require(color is not null &&
        Math.Abs(color.R - expected.R) <= 25 &&
        Math.Abs(color.G - expected.G) <= 25 &&
        Math.Abs(color.B - expected.B) <= 25,
        $"Wrong quadrant color at ({x}, {y}).");
    }
  }

  private static void CheckWebPChunks(ReadOnlySpan<byte> data)
  {
    Require(data.Length >= 12 && data[..4].SequenceEqual("RIFF"u8) && data[8..12].SequenceEqual("WEBP"u8),
      "Missing WebP RIFF header.");
    var chunks = data[12..];
    while (!chunks.IsEmpty)
    {
      Require(chunks.Length >= 8, "Truncated WebP chunk header.");
      var type = chunks[..4];
      Require(!type.SequenceEqual("EXIF"u8) && !type.SequenceEqual("XMP "u8) && !type.SequenceEqual("ICCP"u8),
        "WebP output has a metadata chunk.");
      var size = BinaryPrimitives.ReadUInt32LittleEndian(chunks[4..8]);
      var paddedSize = (ulong)size + (size & 1);
      Require(paddedSize <= (ulong)(chunks.Length - 8), "Truncated WebP chunk.");
      chunks = chunks[(8 + (int)paddedSize)..];
    }
  }

  private static void Require(bool condition, string message)
  {
    if (!condition)
    {
      throw new InvalidOperationException(message);
    }
  }
}
