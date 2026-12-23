# AGENTS.md

Notes for anyone, human or AI agent, changing this code. `README.md` says what the tool does; this file covers how
to build it and change it.

## What this is

A command-line tool in C# on .NET 9 (`net9.0`) that extracts the text from a PDF with the `UglyToad.PdfPig`
package (version `1.7.0-custom-5`). It prints the text page by page and also writes it next to the PDF as a `.txt`
file with the same name.

## Commands

```bash
dotnet build PDFTestExtractor.sln
dotnet run --project PDFTestExtractor -- PDFTestExtractor/SampleFiles/sample.pdf
dotnet publish PDFTestExtractor/PDFTestExtractor.csproj -c Release -r <rid>   # one self-contained file per platform
dotnet run --project PDFTestExtractor -- --version
```

The program takes one argument, the path to a `.pdf` file. With none it prints a usage line; `--version` (or `-v`)
prints `PDFTestExtractor <version>` and exits. There are no tests yet.

## Layout

- `PDFTestExtractor.sln`: the solution at the root; use this one.
- `PDFTestExtractor/PDFTestExtractor.sln`: a second solution inside the project folder that points at the same
  project. Either works; keep them in step if you add projects.
- `PDFTestExtractor/Program.cs`: the whole program.
  - `Main` checks the argument (present, exists, `.pdf` extension) and prints errors rather than throwing.
  - `ExtractTextFromPdf` reads each page's `Text` and adds a `--- Page N ---` header for non-empty pages.
- `PDFTestExtractor/SampleFiles/sample.pdf`: a made-up four-page PDF to try it on (CI runs the tool on it). Never
  add real documents here: the repo is public. The real health-claim samples it once held were purged from history.
- `PDFTestExtractor/Assets/`: the icon (see below).
- `.github/workflows/build.yml`: CI. Builds with warnings as errors, runs the tool on a sample PDF, publishes every
  platform, refreshes the `latest` pre-release from `main`, and makes a release on a `v*` tag (its notes start with
  `packaging/release-install.md`). `tools/check_exe_icon.py` checks the Windows `.exe` kept its icon.

## Rules that keep it working

- **One self-extracting file, not native AOT.** The project publishes self-contained with `PublishSingleFile`,
  `IncludeNativeLibrariesForSelfExtract` and `IncludeAllContentForSelfExtract`. Don't turn on `PublishAot` or
  trimming: PdfPig finds its content-stream operators by reflection, and a trimmed/AOT build starts but fails on
  every PDF ("An operation type was defined without the public const Symbol being declared").
- **The version** is set once, `<Version>` in `PDFTestExtractor.csproj`; tag releases `v<that version>`.
- **The icon.** `Assets/AppIcon.svg` (and `AppIcon-small.svg`, the same picture with heavier lines for 24 px and
  under) is the source; `Assets/make-icons.sh` renders `AppIcon.ico` (embedded in the `.exe` via
  `ApplicationIcon`), `AppIcon.png` and `AppIcon.icns`. Change the SVGs, run the script, look at the small sizes,
  and commit what it writes. It shows a PDF page whose text comes out in a terminal prompt; keep it distinct from
  the sibling PDFTextExtractor and PDFToImageExtractor icons.
- **It writes a file.** A run on a sample PDF creates a `.txt` beside it in `SampleFiles/`. Don't commit those.
  `.gitignore` keeps those, `bin/` and `obj/` out.

## Making a change

- Check by running it on the sample PDF, since there are no tests.
- Update `README.md` if the arguments or output change.
