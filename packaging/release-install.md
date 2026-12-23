<!-- The start of every tagged release's notes (build.yml prepends it to GitHub's generated changelog). -->
## Install

One download per system, a single program with everything inside (no .NET to install). It's a command-line
tool: run it from a terminal with the path to a PDF, and it prints the text and saves it beside the PDF as a `.txt`.

- **Windows** (`win-x64`, `win-arm64`, `win-x86`): unzip and run `PDFTestExtractor.exe file.pdf`.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar and run `./PDFTestExtractor file.pdf`. It
  isn't signed with an Apple developer ID, so the first time macOS blocks it ("Apple could not verify
  PDFTestExtractor is free of malware"): choose **Done**, then open **System Settings › Privacy & Security**, scroll
  down to the note about PDFTestExtractor and click **Allow Anyway** / **Open Anyway**, then run it again. If that
  doesn't work, clear the download mark once in Terminal, in the folder you unpacked it to:
  ```bash
  xattr -d com.apple.quarantine PDFTestExtractor
  ```
- **Linux** (`linux-x64`, `linux-arm64`; `linux-musl-x64` for Alpine): untar and run `./PDFTestExtractor file.pdf`.

`PDFTestExtractor --version` prints its version.
