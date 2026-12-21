# Developer Tools

A compact Blazor WebAssembly app with practical developer utilities for text, JSON, SQL, GUIDs, timestamps, JWTs, table data, and timezone conversion.

## Features

- Line Break Toolkit: Convert pasted lines into CSV, quoted lists, and SQL helper snippets.
- SQL Formatter: In-place SQL formatting with clause breaks and indentation options.
- Tabular Data Formatter: Convert between CSV, JSON, SQL, and Markdown tables.
- String Workbench: JSON/SQL formatting, casing transforms, encoding/decoding, and line operations.
- JSON Refiner: Validate, format/minify, sort, and prune JSON fields.
- JSON to Code: Generate C# and TypeScript models from JSON payloads.
- Diff Viewer: Monaco-based side-by-side comparison with fullscreen support.
- GUID Helpers: New GUID + GUID <-> Long/Int conversions.
- Unix Timestamp Converter: Timestamp/date round-trip (seconds and milliseconds).
- Time Zone Converter: Convert date-time across source and target zones.
- JWT Decoder: Decode and inspect JWT tokens locally.

## Tech Stack

- .NET 11 (`net11.0`)
- Blazor WebAssembly
- Tailwind CSS 4 (precompiled local stylesheet)
- BlazorMonaco (diff editor)
- Newtonsoft.Json

## Getting Started

### Prerequisites

- .NET SDK 10.0+

### Run locally

```bash
dotnet restore DevTools.sln
dotnet build DevTools.sln
dotnet run --project DevTools/DevTools.csproj
```

Then open the local URL printed by `dotnet run`.

### Update styles

The app ships a precompiled Tailwind stylesheet. After changing Tailwind
classes or theme settings, rebuild it and include the generated CSS in the
same commit.

```bash
npm ci
npm run build:css
```

## Project Structure

```text
DevTools.sln
DevTools/
  Pages/               # Tool pages
  Shared/              # Layout/navigation
  wwwroot/             # Static assets and JS helpers
  Program.cs           # Blazor WASM bootstrap
```

## Cloudflare deployment

The Worker `developer-tools-website` serves
[Developer Tools](https://www.prasathramasamy.com/developer-tools/) as static
assets. Configure the existing Worker in **Settings → Build** with these
Workers Builds settings.

| Setting | Value |
| --- | --- |
| Git repository | `rprasath/developer-tools` |
| Production branch | `main` |
| Root directory | Repository root |
| Build command | `python3 scripts/build-cloudflare.py` |
| Deploy command | `npx --yes wrangler@4.176.0 deploy` |
| Non-production branch builds | Disabled |

The build script installs the .NET 11 SDK if needed, publishes the Blazor app,
and prepares the files in `publish/site` for the `/developer-tools/` route.
The GitHub Pages workflow still publishes its own build to `gh-pages`.

## Contributing

Contributions are welcome.

1. Fork the repository
2. Create a branch
3. Make your changes
4. Run build locally
5. Open a pull request

## Security & Privacy

Most processing is done client-side in the browser. Validate any sensitive workflow before sharing production data.
