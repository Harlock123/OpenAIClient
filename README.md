# OpenAIClient

A small .NET console experiment in calling a local language model over HTTP. Despite the name, it talks to
[Ollama](https://ollama.com): it asks the server on `http://localhost:11434` for a 1000-word story with the model
`codellama:34b`, reads the streamed reply and prints the story. It sends no API key and needs none.

## Install

Download the file for your system from the [releases](https://github.com/Harlock123/OpenAIClient/releases)
(the newest build of `main` is the `latest` pre-release). Each is one self-contained program: no .NET to install.
Start Ollama and `ollama pull codellama:34b` first.

- **Windows** (`win-x64`, `win-arm64`): unzip, then in a terminal run `OpenAIClient.exe`.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar, then in Terminal run `./OpenAIClient`.
  It isn't signed with an Apple developer ID, so the first time macOS blocks it: open
  **System Settings › Privacy & Security**, scroll down to the note about OpenAIClient, click **Open Anyway**, and
  run it again. If macOS still refuses, clear the download mark once in the folder you unpacked it to:
  `xattr -dr com.apple.quarantine OpenAIClient`.
- **Linux** (`linux-x64`, `linux-arm64`): untar and run `./OpenAIClient`.

`OpenAIClient --version` (or `-v`) prints the version and exits.

## Build

```bash
dotnet build OpenAIClient.sln -c Release -warnaserror
dotnet run --project OpenAIClient
```

See [AGENTS.md](AGENTS.md) for how the code fits together.
