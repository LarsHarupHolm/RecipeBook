using ImageMagick;
using ImageMagick.Configuration;
using RecipeBook.LinuxImageSpike;
using System.Runtime.InteropServices;

if (!OperatingSystem.IsLinux() || RuntimeInformation.ProcessArchitecture != Architecture.X64 || args.Length < 2)
{
  Console.Error.WriteLine("Run on Linux x64 with prepare <directory>, verify <directory>, or measure <directory> <fixture>.");
  return 1;
}

if (args is ["prepare", var outputDirectory])
{
  SyntheticFixtures.Prepare(outputDirectory);
  return 0;
}

var configuration = ConfigurationFiles.Default;
configuration.Policy.Data = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, configuration.Policy.FileName));
MagickNET.Initialize(configuration);

if (args is ["verify", var fixtureDirectory])
{
  Console.WriteLine(MagickNET.ImageMagickVersion);
  Console.WriteLine($"Delegates: {MagickNET.Delegates}");
  ImageChecks.Verify(fixtureDirectory);
  return 0;
}

if (args is ["measure", var inputDirectory, var fixture])
{
  ImageChecks.Measure(inputDirectory, fixture);
  return 0;
}

Console.Error.WriteLine("Expected prepare, verify or measure with its fixture arguments.");
return 1;
