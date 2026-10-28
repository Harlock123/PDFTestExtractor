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
dotnet run --project PDFTestExtractor -- "PDFTestExtractor/SampleFiles/COB TEST_INST (1).pdf"
dotnet publish PDFTestExtractor -c Release -r <rid>    # PublishAot is on: a native single binary per platform
```

The program takes one argument, the path to a `.pdf` file. With none it prints a usage line. There are no tests yet.

## Layout

- `PDFTestExtractor.sln`: the solution at the root; use this one.
- `PDFTestExtractor/PDFTestExtractor.sln`: a second solution inside the project folder that points at the same
  project. Either works; keep them in step if you add projects.
- `PDFTestExtractor/Program.cs`: the whole program.
  - `Main` checks the argument (present, exists, `.pdf` extension) and prints errors rather than throwing.
  - `ExtractTextFromPdf` reads each page's `Text` and adds a `--- Page N ---` header for non-empty pages.
- `PDFTestExtractor/SampleFiles/`: two sample PDFs and a `.docx` to try it on.

## Rules that keep it working

- **Native AOT.** `PublishAot` and `InvariantGlobalization` are set. Avoid reflection-heavy code or packages that
  don't support trimming, or the published build will warn or fail.
- **It writes a file.** A run on a sample PDF creates a `.txt` beside it in `SampleFiles/`. Don't commit those.
  There is no `.gitignore`, so also keep `bin/` and `obj/` out of commits.

## Making a change

- Check by running it on the sample PDFs, since there are no tests.
- Update `README.md` if the arguments or output change.
