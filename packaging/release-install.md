<!-- The start of every tagged release's notes (build.yml prepends it to GitHub's generated changelog). -->
## Install

One download per system, with everything inside (no .NET to install). OpenAIClient is a console program: it asks
a local [Ollama](https://ollama.com) server on `http://localhost:11434` for a story with the model `codellama:34b`
(`ollama pull codellama:34b` first) and prints it. It needs no API key.

- **Windows** (`win-x64`, `win-arm64`): unzip, then in a terminal run `OpenAIClient.exe`.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar, then in Terminal run `./OpenAIClient`. It
  isn't signed with an Apple developer ID, so the first time macOS blocks it: open **System Settings › Privacy &
  Security**, scroll down to the note about OpenAIClient and click **Open Anyway**, then run it again. If macOS
  still refuses, clear the download mark once, in the folder you unpacked it to:
  ```bash
  xattr -dr com.apple.quarantine OpenAIClient
  ```
- **Linux** (`linux-x64`, `linux-arm64`): untar and run `./OpenAIClient`.

`OpenAIClient --version` prints its version.
