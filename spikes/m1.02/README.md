# M1.02 Linux image processing spike

The spike uses Magick.NET Q8 x64 with synthetic inputs. It runs on demand outside `RecipeBook.slnx`, regular CI, publishing, and the application's dependency graph.

## Reproduce the Linux run

From the repository root in PowerShell, use the SDK pinned by `global.json` and an x64 Linux Docker engine.

```powershell
$project = 'spikes/m1.02/RecipeBook.LinuxImageSpike.csproj'
dotnet restore $project --locked-mode
dotnet build $project --configuration Release --no-restore
$spikeBuild = (Resolve-Path spikes/m1.02/bin/Release/net10.0).Path
$sdkImage = 'mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff'
docker pull --platform linux/amd64 $sdkImage
docker run --rm --pull never --platform linux/amd64 --network none --read-only `
  --memory 512m --memory-swap 512m --cpus 1 --cap-drop ALL --security-opt no-new-privileges `
  --tmpfs /tmp:rw,noexec,nosuid,nodev,size=64m `
  --mount "type=bind,source=$spikeBuild,target=/spike,readonly" $sdkImage bash /spike/verify.sh
```

The runner checks native links, generates fixtures in container-local temporary storage, verifies conversions and rejections, and reports four serial operations per format in a fresh .NET process. A failed check exits nonzero. The operating system's peak resident memory includes managed and native allocations, and is cumulative within each process. The first conversion includes the first file read and codec use in that process. The timer excludes fixture generation, process startup, policy initialization and output verification. Later runs may benefit from the file cache and warmed JIT. Each test and measurement process has a 45-second deadline.

The trial settings are 20,000,000 input bytes, 8192 pixels per axis, 16,000,000 pixels total, a 128 MiB ImageMagick pixel-cache budget, zero disk and mapped pixel-cache budget, and one ImageMagick thread. WebP outputs use quality 80 and long edges of up to 1920 and 400 pixels. The isolated test has a 512 MiB Linux cgroup memory ceiling and one CPU of quota. The ImageMagick caps govern specific resources. The cgroup ceiling covers the process and native codec allocations. The measurements characterize the synthetic cases on this host.

## Fixture provenance

`SyntheticFixtures.cs` generates the JPEG, PNG and WebP files from four colored quadrants measuring 4032 × 3024 pixels. Their EXIF description is synthetic and both GPS coordinates are zero. The JPEG records a 90° clockwise EXIF orientation. The checked-in `pattern.heic` was produced from that JPEG using Ubuntu 24.04 `heif-enc` 1.17.6-1ubuntu4.10 with its x265 plugin and libx265 3.5-2build1. Run the spike executable with `prepare <directory>` on Linux, then run `heif-enc -q 90 <directory>/pattern.jpg -o pattern.heic` to recreate it. The generator is only needed to replace the checked-in HEIC fixture.

The HEIC is a single 8-bit 4:2:0 HEVC image with an `irot` transform of 270° counterclockwise, confirmed by `heif-info`. Its SHA-256 is `d0360a7ea2bbc6075554fafa2fd6d0367220bc2839a455cbabf6e69d43d7ddaf`. The verifier reads the true file format and requires the EXIF and GPS fields to be present in each source. It checks both WebP dimensions and four quadrant colors, then checks the decoded profiles and RIFF chunk headers for metadata. The JPEG exercises EXIF rotation. The HEIC exercises rotation during decoding and confirms that later orientation handling preserves the result. EXIF-only HEIC orientation, sequences, high-bit-depth captures, and files from physical phones are outside this fixture set. [ImageMagick HEIC decoder](https://github.com/ImageMagick/ImageMagick/blob/dcec873ede2912a1b045a50fd54cd138ee5f3fa4/coders/heic.c)

The Linux Magick.NET HEIC write probe returned `NoEncodeDelegateForThisImageFormat`. The conversion path writes WebP. The runner also checks that a GIF with a JPEG extension, truncated PNG, empty file, and files above the trial byte, pixel-count and width limits are rejected.

## Dependency and license review

The locked package pair `Magick.NET-Q8-x64` and `Magick.NET.Core` is version 15.1.1. Both package manifests declare Apache-2.0. The x64 package's `Notice.txt` lists the bundled native sources, versions and license text. The Linux probe and `ldd` check establish that the JPEG, PNG, WebP and HEIC paths work with the bundled codecs and the base Ubuntu runtime. [Magick.NET-Q8-x64](https://www.nuget.org/packages/Magick.NET-Q8-x64/15.1.1) · [Magick.NET.Core](https://www.nuget.org/packages/Magick.NET.Core/15.1.1) · [Static linking notes](https://github.com/dlemstra/Magick.NET/blob/15.1.1/docs/CrossPlatform.md)

| Bundled component | Version | License in package notice |
| --- | --- | --- |
| ImageMagick | 7.1.2-36 | ImageMagick License, with attribution and license-copy terms for redistribution |
| libjpeg-turbo | 3.2.1 | IJG and Modified BSD terms, with zlib terms for applicable portions |
| libpng | 1.6.59 | PNG Reference Library License v2 |
| libwebp | 1.6.0 | BSD-style terms |
| libheif and libde265 | 1.23.7 and 1.1.3 | GNU LGPL with LGPLv3 and GPLv3 texts in the notice |

The package also ships notices for other bundled delegates. Keep the upstream notices with any future binary distribution. The HEIC components are statically bundled within the native library. Any future distribution that carries that library needs a review of the corresponding-source and relinking obligations for the exact artifact, as well as an HEVC patent review for the intended use and distribution. The local spike uses NuGet restore and commits only source and synthetic input. Its successful decode is technical evidence for the candidate. [ImageMagick License](https://imagemagick.org/license/) · [GNU LGPLv3 §4](https://www.gnu.org/licenses/lgpl%2Bgpl-3.0-standalone.html) · [HEVC pool scope](https://accessadvance.com/topic-what-do-we-license/)

The NuGet audit covers the managed package IDs. The upstream release notes and advisories for ImageMagick, libheif and libde265 were reviewed against the versions in `Notice.txt`. Release 15.1.1 includes ImageMagick's November HEIC decoder fix, and libheif 1.23.7 is the October security release. Native dependency review remains part of any later adoption or upgrade. [Magick.NET release notes](https://github.com/dlemstra/Magick.NET/releases/tag/15.1.1) · [ImageMagick advisories](https://github.com/ImageMagick/ImageMagick/security/advisories) · [libheif release notes](https://github.com/strukturag/libheif/releases/tag/v1.23.7) · [libde265 advisories](https://github.com/strukturag/libde265/security/advisories)
