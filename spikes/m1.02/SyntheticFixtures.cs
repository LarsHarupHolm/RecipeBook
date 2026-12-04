using ImageMagick;
using ImageMagick.Drawing;

namespace RecipeBook.LinuxImageSpike;

internal static class SyntheticFixtures
{
  public const uint Width = 4032;
  public const uint Height = 3024;

  public static void Prepare(string directory)
  {
    Directory.CreateDirectory(directory);

    using var image = CreatePattern(Width, Height);
    Write(image, directory, "pattern.png", MagickFormat.Png);
    Write(image, directory, "pattern.webp", MagickFormat.WebP);

    var exif = image.GetExifProfile() ?? throw new InvalidOperationException("Synthetic EXIF profile missing.");
    exif.SetValue(ExifTag.Orientation, (ushort)Orientation.RightTop);
    image.SetProfile(exif);
    image.Orientation = Orientation.RightTop;
    Write(image, directory, "pattern.jpg", MagickFormat.Jpeg);

    using var small = CreatePattern(128, 96);
    Write(small, directory, "small.png", MagickFormat.Png);
    Write(small, directory, "gif-disguised-as-jpeg.jpg", MagickFormat.Gif);

    using var large = new MagickImage(MagickColors.White, 5000, 4000);
    Write(large, directory, "too-many-pixels.png", MagickFormat.Png);
    using var wide = new MagickImage(MagickColors.White, 8193, 32);
    Write(wide, directory, "too-wide.png", MagickFormat.Png);

    File.WriteAllBytes(Path.Combine(directory, "empty.jpg"), []);
    // Keep only the PNG signature so a format match still requires the decoder to validate the file.
    File.WriteAllBytes(Path.Combine(directory, "truncated.png"), [137, 80, 78, 71, 13, 10, 26, 10]);
    using var largeFile = File.Create(Path.Combine(directory, "too-many-bytes.png"));
    largeFile.SetLength(ImageChecks.MaxInputBytes + 1);
  }

  private static MagickImage CreatePattern(uint width, uint height)
  {
    var image = new MagickImage(MagickColors.Red, width, height)
    {
      ColorSpace = ColorSpace.sRGB,
      Quality = 90,
      Orientation = Orientation.TopLeft,
    };

    new Drawables()
      .FillColor(MagickColors.Lime)
      .Rectangle(width / 2, 0, width - 1, height / 2 - 1)
      .FillColor(MagickColors.Blue)
      .Rectangle(0, height / 2, width / 2 - 1, height - 1)
      .FillColor(MagickColors.Yellow)
      .Rectangle(width / 2, height / 2, width - 1, height - 1)
      .Draw(image);

    var exif = new ExifProfile();
    exif.SetValue(ExifTag.ImageDescription, "RecipeBook synthetic color quadrants");
    exif.SetValue(ExifTag.GPSLatitudeRef, "N");
    exif.SetValue(ExifTag.GPSLatitude, [new Rational(0), new Rational(0), new Rational(0)]);
    exif.SetValue(ExifTag.GPSLongitudeRef, "E");
    exif.SetValue(ExifTag.GPSLongitude, [new Rational(0), new Rational(0), new Rational(0)]);
    image.SetProfile(exif);
    return image;
  }

  private static void Write(MagickImage image, string directory, string name, MagickFormat format)
  {
    image.Write(Path.Combine(directory, name), format);
  }
}
