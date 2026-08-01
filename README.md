# Say This — phonemizer helper (GPL-3.0)

This is the complete source of `SayThis.Phonemizer.exe`, the out-of-process helper that ships
inside the [Say This](https://saythis.net) app package.

It exists for licence isolation. [eSpeak NG](https://github.com/espeak-ng/espeak-ng) is
GPL-3.0-or-later, and [KokoroSharp](https://github.com/Lyrcaxis/KokoroSharp) loads it as an
in-process native library. Running that combination inside the main Say This process would make
the whole application a GPL work. Instead it lives here, in its own executable, and the app talks
to it over stdin/stdout — one line of text in, one line of phonemes out. The protocol is
documented at the top of [`Program.cs`](src/SayThis.Phonemizer/Program.cs).

Because this helper links against eSpeak NG, it is itself licensed under the **GNU General Public
License v3.0** (see [`LICENSE`](LICENSE)). This repository is published so that everyone who
receives a Say This binary can obtain the corresponding source for the GPL portion of it, as
GPL-3.0 requires.

## What is here

| Path | |
|---|---|
| `src/SayThis.Phonemizer/Program.cs` | the helper itself |
| `src/SayThis.Phonemizer/SayThis.Phonemizer.csproj` | project file |
| `build/VcRuntime.targets` | deploys the MSVC runtime beside the native DLLs |
| `Directory.Build.props` | shared compiler settings |

Nothing else from the Say This repository is needed to build it.

## Building

Requires the .NET 10 SDK and, for `build/VcRuntime.targets`, the Visual Studio "Desktop
development with C++" workload (that target copies the VC++ redistributable next to the native
libraries; pass `/p:VcRedistDir=<path>` to point it elsewhere).

```
dotnet build src/SayThis.Phonemizer/SayThis.Phonemizer.csproj -c Release -p:Platform=x64
```

The eSpeak NG binaries and data are not in this repository — they are restored from the
KokoroSharp NuGet package, which bundles them under `content/espeak/`.

## Corresponding source for the other GPL components

The eSpeak NG library shipped in Say This is the prebuilt binary bundled in **KokoroSharp 0.6.7**
(NuGet), under `content/espeak/`. Its source is at
[github.com/espeak-ng/espeak-ng](https://github.com/espeak-ng/espeak-ng); it is redistributed
unmodified.

## Versions

Tags here match the Say This release whose helper they correspond to, e.g. `v0.2.2`.

The rest of Say This is proprietary and is not part of this repository.
