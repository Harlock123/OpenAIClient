# AGENTS.md

Notes for anyone, human or AI agent, changing this code. README.md says how to install and run it.

## What this is

A small .NET 8 console experiment in calling a local language model over HTTP. Despite the name, what runs is
`OllamaClient`. It sends one fixed prompt (write a 1000-word story) to an Ollama server's `/api/generate` with the
model `codellama:34b`, reads the streamed reply line by line, and prints the story. It uses only the base class
library: `HttpClient` and `System.Text.Json`, with no NuGet packages.

## Commands

```bash
dotnet build OpenAIClient.sln -c Release -warnaserror   # needs a .NET 8 or newer SDK (net8.0); CI builds this way
dotnet run --project OpenAIClient                       # needs Ollama on http://localhost:11434 with codellama:34b pulled
dotnet run --project OpenAIClient -- --version          # prints "OpenAIClient <Version>" and exits 0
```

The only argument is `--version` (or `-v`). There are no settings or environment variables: the server address,
model and prompt are in `OllamaClient.cs`. There are no tests.

## Releases

`.github/workflows/build.yml` builds on every push, then publishes one self-contained single-file program per
platform (win-x64, win-arm64, linux-x64, linux-arm64, osx-x64, osx-arm64; the macOS ones on `macos-15`). Pushes to
main refresh the `latest` pre-release; a `v*` tag makes a release whose notes start with
`packaging/release-install.md`. The version is set in one place, `<Version>` in `OpenAIClient/OpenAIClient.csproj`;
tag `v<Version>`. CI checks that each publish folder holds the program and nothing else.

## Layout

- `OpenAIClient/Program.cs`: `Main` answers `--version`, otherwise makes an `OllamaClient`, calls `GenerateStoryAsync` and prints the result.
- `OpenAIClient/OllamaClient.cs`: `OllamaClient` (base URL defaults to `http://localhost:11434`), with
  `OllamaRequest` and `OllamaResponse`.
  - The reply is newline-delimited JSON. Each line's `response` is appended until `done` is true.
  - Double line breaks then become single ones, and the text is trimmed.
- `OpenAIClient/Assets/`: the icon (see below).
- `OpenAIClient/OpenAIClient.cs`: an earlier generic client that posts `{ "prompt": ... }` to a given URL and reads
  a `Result` field. The `.csproj` excludes it from the build (`<Compile Remove="OpenAIClient.cs" />`), so it is
  kept only for reference.

## Rules that keep it working

- **Errors come back as text.** `GenerateStoryAsync` catches every exception and returns
  `Error generating story: ...` instead of throwing. Callers that need to tell failure from success must change
  that.
- **Keep `OllamaResponse`'s `[JsonPropertyName]` attributes.** Ollama's fields are lowercase, and
  `System.Text.Json` matches names case-sensitively by default.
- **`OpenAIClient.cs` is not compiled.** To use it, remove the `Compile Remove` line. It has no namespace and
  doesn't match Ollama's or OpenAI's API as written.
- **No API keys in the code.** Nothing here sends a key. If you add a hosted API, read the key from the environment
  or user secrets, never from a committed file.
- **The icon.** `OpenAIClient/Assets/AppIcon.svg` (a model's reply streaming into a speech bubble, cursor at the
  end) is the source, with `AppIcon-small.svg` drawn on a 16-unit grid for 16 to 24 px. After changing either, run
  `OpenAIClient/Assets/make-icons.sh` and commit the `.ico`, `.png` and `.icns` it writes. The `.ico` is the
  `.exe`'s `ApplicationIcon`. It's a console program, so there is no window, app bundle or desktop entry.
- **Nothing but the program in a release.** Publish output must stay one file. If a settings file is ever added,
  keep it out of publish and the bundle (`CopyToPublishDirectory=Never`, `ExcludeFromSingleFile=true`) and commit a
  placeholder `.example` instead; CI fails if anything else lands in the publish folder.
