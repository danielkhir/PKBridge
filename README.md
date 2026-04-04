# PKBridge

A CLI tool for extracting Pokemon and save-file information from PKHex-readable files.

Currently supports output into CSV and a SQLite database.

## Setup

```bash
dotnet restore
dotnet build
```

## Help
```md
Description:
  PKBridge CLI

Usage:
  PKBridge [options]

Options:
  -i, --input <input>    The path to the .sav file.
  -o, --output <output>  The folder to save results. [default: ./output]
  -s, --format <format>  Export format: 'csv' or 'db'. [default: db]
  -?, -h, --help         Show help and usage information
  --version              Show version information
```

## Usage

```bash
dotnet run -- -i "./saves/emerald.sav" -o "./output" -s db
```