using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Diagnostics;
using System.Globalization;

const string BodyFont = "Inter";
const string TitleFont = "Lora";
const string RecipeTitle = "Æblegrød med blåbær og fløde";
const int SampleCount = 4;

if (args.Length != 1)
{
  Console.Error.WriteLine("Usage: RecipeBook.LinuxPdfSpike <output.pdf>");
  return 1;
}

QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.UseSystemFonts = false;
QuestPDF.Settings.FontDiscoveryPath = null;
QuestPDF.Settings.ThrowOnMissingFontFamilies = true;
QuestPDF.Settings.ThrowOnMissingTextGlyphs = true;

var fontDirectory = Path.Combine(AppContext.BaseDirectory, "Fonts");
FontManager.RegisterFontFromFile(Path.Combine(fontDirectory, "Inter.ttf"));
FontManager.RegisterFontFromFile(Path.Combine(fontDirectory, "Lora.ttf"));

var danish = CultureInfo.GetCultureInfo("da-DK");
var creamQuantity = 1.5m.ToString("0.0", danish);
var document = Document.Create(document =>
{
  document.Page(page =>
  {
    page.Size(PageSizes.A4);
    page.Margin(48);
    page.DefaultTextStyle(style => style.FontFamily(BodyFont).FontSize(12).LineHeight(1.3f));

    page.Content().Column(recipe =>
    {
      recipe.Spacing(10);
      recipe.Item().Text(RecipeTitle).FontFamily(TitleFont).FontSize(28);
      recipe.Item().Text("4 portioner · 25 minutter");
      recipe.Item().PaddingTop(14).Text("INGREDIENSER").FontSize(14);
      recipe.Item().Text("4 æbler");
      recipe.Item().Text("100 g blåbær");
      recipe.Item().Text($"{creamQuantity} dl fløde");
      recipe.Item().PaddingTop(14).Text("SÅDAN GØR DU").FontSize(14);
      recipe.Item().Text("1. Skær æblerne i både, og kog dem møre med lidt vand.");
      recipe.Item().Text("2. Rør blåbærrene i, og lad grøden køle af.");
      recipe.Item().Text("3. Servér grøden med kold fløde.");
    });
  });
}).WithMetadata(new DocumentMetadata { Title = RecipeTitle });

using var process = Process.GetCurrentProcess();
for (var sample = 1; sample <= SampleCount; sample++)
{
  var cpuBefore = process.TotalProcessorTime;
  var started = Stopwatch.GetTimestamp();
  var pdf = document.GeneratePdf();
  var elapsed = Stopwatch.GetElapsedTime(started);
  var cpu = process.TotalProcessorTime - cpuBefore;
  process.Refresh();
  var peakRssKiB = process.PeakWorkingSet64 / 1024;
  Console.WriteLine(FormattableString.Invariant(
    $"Render {sample}: wall={elapsed.TotalMilliseconds:F1} ms CPU={cpu.TotalMilliseconds:F1} ms RSS={peakRssKiB} KiB PDF={pdf.Length} B"));

  if (sample == 1)
  {
    await File.WriteAllBytesAsync(args[0], pdf);
  }
}

return 0;
