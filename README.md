# PDFTestExtractor

<img src="PDFTestExtractor/Assets/AppIcon.png" alt="PDFTestExtractor icon" width="96" align="right">

A simple command-line utility that extracts the text from a supplied PDF file. It prints the text page by page and
also saves it beside the PDF as a `.txt` file with the same name.

```bash
PDFTestExtractor <path-to-pdf-file>
PDFTestExtractor --version     # or -v: prints "PDFTestExtractor <version>"
```

## Install

Download the file for your system from the [latest release](https://github.com/Harlock123/PDFTestExtractor/releases/latest)
(or the rolling `latest` pre-release, built from every push to `main`). Each one is a single program with
everything inside: there's no .NET to install.

- **Windows** (`win-x64`, `win-arm64`, `win-x86`): unzip and run `PDFTestExtractor.exe file.pdf` in a terminal.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar and run `./PDFTestExtractor file.pdf` in
  Terminal. It isn't signed with an Apple developer ID, so the first time macOS blocks it: choose **Done**, then
  open **System Settings › Privacy & Security**, scroll down to the note about PDFTestExtractor and click
  **Allow Anyway** / **Open Anyway**, then run it again. If that doesn't work, clear the download mark once, in the
  folder you unpacked it to:
  ```bash
  xattr -d com.apple.quarantine PDFTestExtractor
  ```
- **Linux** (`linux-x64`, `linux-arm64`; `linux-musl-x64` for Alpine): untar and run `./PDFTestExtractor file.pdf`.
  It's a command-line tool, so there's no app-launcher entry.

## Build

```bash
dotnet build PDFTestExtractor.sln
dotnet publish PDFTestExtractor/PDFTestExtractor.csproj -c Release -r linux-x64   # one self-contained file
```
