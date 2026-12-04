# M1.03 Linux PDF generation spike

This opt-in spike generates one synthetic Danish recipe with QuestPDF. It lives outside `RecipeBook.slnx`, production publishing, ordinary CI and the application's dependency graph.

## Generate and inspect the sample

Run from the repository root in PowerShell with the SDK pinned by `global.json` and an x64 Linux Docker engine.

```powershell
$project = 'spikes/m1.03/RecipeBook.LinuxPdfSpike.csproj'
dotnet restore $project --locked-mode
dotnet build $project --configuration Release --no-restore
$spikeBuild = (Resolve-Path spikes/m1.03/bin/Release/net10.0).Path
$spikeSource = (Resolve-Path spikes/m1.03).Path
$spikeOutput = (New-Item -ItemType Directory -Force artifacts/m1.03).FullName
$sdkImage = 'mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff'
docker pull --platform linux/amd64 $sdkImage
docker run --rm --pull never --platform linux/amd64 --network none --read-only `
  --memory 512m --memory-swap 512m --cpus 1 --cap-drop ALL --security-opt no-new-privileges `
  --tmpfs /tmp:rw,noexec,nosuid,nodev,size=64m `
  --mount "type=bind,source=$spikeBuild,target=/spike,readonly" `
  --mount "type=bind,source=$spikeOutput,target=/output" $sdkImage bash /spike/verify.sh
```

The runner checks both native libraries with `ldd` and renders four times in one process with a 45-second deadline. Wall and process CPU timings cover `GeneratePdf`, including first-use work in that call. Startup, font registration and writing the PDF to disk are outside the timing. Peak resident memory is cumulative and includes managed and native allocations. The first render is saved as `artifacts/m1.03/recipe.pdf`.

Poppler is used separately as an inspection tool. The following disposable container downloads it from Ubuntu's package repositories and uses the same base image.

```powershell
docker run --rm --pull never --platform linux/amd64 `
  --mount "type=bind,source=$spikeSource,target=/spike,readonly" `
  --mount "type=bind,source=$spikeOutput,target=/output" $sdkImage bash -euc `
  'apt-get -qq update && apt-get -qq install --no-install-recommends poppler-utils >/tmp/poppler-install.log && bash /spike/inspect.sh'
```

`inspect.sh` checks the A4 page count, font embedding and Unicode maps, and all ten text lines, including `ÆØÅ`, `æøå` and `1,5`. Open `artifacts/m1.03/recipe.png` to inspect the rasterized page. The PDF, extracted text, inspection reports and PNG are local artifacts under the repository's ignored `artifacts/` directory.

## Font fixtures

The spike uses upstream static regular faces. It registers both files explicitly and disables system fonts and automatic font discovery. The PDF uses Lora for the recipe title and Inter for the body. `pdffonts` verifies that the output uses the two selected families.

| Local file | Original file | SHA-256 |
| --- | --- | --- |
| `Fonts/Inter.ttf` | `extras/ttf/Inter-Regular.ttf` in the [Inter 4.1 release archive](https://github.com/rsms/inter/releases/tag/v4.1) | `40d692fce188e4471e2b3cba937be967878f631ad3ebbbdcd587687c7ebe0c82` |
| `Fonts/Lora.ttf` | `fonts/ttf/Lora-Regular.ttf` at [Lora revision `990d096`](https://github.com/cyrealtype/Lora-Cyrillic/blob/990d096770ec849579270d3031e1b84ea32e1272/fonts/ttf/Lora-Regular.ttf) | `c72a925082ba55885e7b4ead25d34a3c91fa44edda72a16a3a2983fc7fa7cef3` |

Both font files are unmodified and use the SIL Open Font License 1.1. The accompanying notices preserve the upstream copyright and license texts. The OFL permits embedding font subsets in PDFs. [Inter notice](Fonts/Inter-OFL.txt) · [Lora notice](Fonts/Lora-OFL.txt) · [OFL FAQ §§1.10–1.13](https://openfontlicense.org/ofl-faq/)

## QuestPDF licensing and dependency review

Reviewed on 4 December 2026. QuestPDF `2026.9.2` ships the Community License and License Selection Guide version 3.0, effective 6 July 2026. RecipeBook qualifies for this spike under the open-source project category because the project is publicly distributed under the OSI-approved MIT License. This finding uses the documented household application scope and the Guide's exclusion for projects structured primarily to avoid commercial licensing fees. It requires no assumptions about personal revenue. QuestPDF remains subject to its source-available Community terms. Those terms permit compiled redistribution as part of qualifying applications with proprietary notices preserved. Reassess eligibility if the operator, distribution model or use changes. [RecipeBook MIT License](../../LICENSE) · [OSI MIT listing](https://opensource.org/license/mit) · [License included in the release](https://github.com/QuestPDF/QuestPDF/blob/2026.9.2/LICENSE.md) · [License Selection Guide](https://www.questpdf.com/license/guide.html)

The package has zero managed NuGet dependencies for `net10.0`. It bundles the Linux native Skia and qpdf binaries. Release `2026.9.2` uses Skia m158 and follows the qpdf 12.4.1 update in `2026.9.1`. Skia's bundled notice uses BSD 3-Clause terms and qpdf's uses Apache 2.0. The package's `ExternalDependencyLicenses/` directory includes further notices for components such as FreeType, HarfBuzz, JPEG, PNG, WebP and the bundled Lato fonts. The spike commits the font notices and restores QuestPDF from NuGet. Preserve QuestPDF's proprietary and applicable third-party notices when packaging future binaries. [NuGet metadata](https://www.nuget.org/packages/QuestPDF/2026.9.2) · [QuestPDF release history](https://github.com/QuestPDF/QuestPDF/releases)

The NuGet audit reported no known vulnerabilities in its configured sources. QuestPDF's published advisory concerned its package-test workflow and identifies released packages as unaffected. qpdf 12.4.1 includes the patch named in `GHSA-32m2-2vwh-qvhw`. The NuGet result does not independently cover the bundled native components. [QuestPDF advisories](https://github.com/QuestPDF/QuestPDF/security/advisories) · [qpdf advisory](https://github.com/qpdf/qpdf/security/advisories/GHSA-32m2-2vwh-qvhw)

## Findings and limits

The A4 sample was readable in the Poppler 24.02.0 raster. The title, quantities and three instructions were visible and the text layer contained all expected Danish glyphs. Poppler reported bounding-box warnings for Inter's Type 3 glyphs in the static TrueType run and an exploratory static OpenType run. Both rendered and extracted correctly during inspection. Lora's retained static face embedded as CID TrueType. The trial PDF is untagged and this run covers a single short recipe. Retest the font and accessibility behavior for production PDF exports. The measured Linux SDK container is local runtime evidence. App Service F1 behavior remains open.
