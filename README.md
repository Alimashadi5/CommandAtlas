# CommandAtlas

[![Public beta 1.7.2](https://img.shields.io/badge/beta-1.7.2-0969da)](https://github.com/Alimashadi5/CommandAtlas/releases/tag/v1.7.2-beta.1)
[![Windows build](https://github.com/Alimashadi5/CommandAtlas/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/Alimashadi5/CommandAtlas/actions/workflows/build.yml)
[![License GPL v3](https://img.shields.io/badge/license-GPLv3-57606a)](LICENSE)

**Find Windows commands by task, in Persian or English.** Search 1,932 CMD and PowerShell entries offline, review examples and copy the command you need.

**[Download for Windows x64](https://github.com/Alimashadi5/CommandAtlas/releases/download/v1.7.2-beta.1/CommandAtlas-v1.7.2-Portable.zip)** · [راهنمای فارسی](README.fa.md) · [Release notes and checksums](https://github.com/Alimashadi5/CommandAtlas/releases/tag/v1.7.2-beta.1)

![CommandAtlas showing bilingual examples for changing directories](docs/images/example.png)

## Start here

1. Download **CommandAtlas-v1.7.2-Portable.zip** above. This beta is unsigned.
2. Extract the entire folder to a writable location on 64-bit Windows 10 or 11 with .NET Framework 4.8.
3. Open **CommandAtlas.exe**. No installer or admin rights are required for browsing.
4. Press **Ctrl+K**. Try **uninstall driver**, **restart print spooler**, **Get-Service** or **پاک کردن درایور**. Press **Esc** to go back.

The app displays and copies examples. It does not run them. Suggestions use local rules and synonyms. Check the target, privileges and Windows version before using a command. Some entries describe legacy or optional tools.

| Library | Entries |
| --- | ---: |
| CMD | 290 |
| PowerShell | 1,642 |
| Command cards, including syntax and checks | 9,933 |

<details>
<summary>Walkthrough · Troubleshoot a printer service</summary>

The printing guide separates a running service from a stopped one. Pick one method that fits the current state. Preview and study cards explain changes before you attempt them.

![Print service walkthrough](docs/images/printing.png)

</details>

### Keep your notes private

Favorites, personal commands, preferences and notes live in **UserData.db** beside the executable, without encryption. Never share that file. To upgrade, close both versions, back it up and copy it into the newly extracted folder. Keep the new **Commands.db**. A revised example can have a different note key. Retain your backup.

## Build

The C# desktop app uses WPF and SQLite. A Python build script turns the editable SQL catalog into a local database. The portable app needs no Python installation.

Run `./build.ps1 -Test` from the repository root in PowerShell to build the ZIP and open each command page in an isolated test window. The tests do not execute the examples. [Build requirements and contribution guide](CONTRIBUTING.md)

## Support

Did a search miss the command you expected? [Suggest a phrase or report an issue](https://github.com/Alimashadi5/CommandAtlas/issues/new/choose) using fictional examples.

## License

Created and directed by Alisa, with AI-assisted implementation using OpenAI Codex.

Application and build code © 2026 Alisa, [GPL-3.0-only](LICENSE). The catalog and third-party material have [separate notices](THIRD_PARTY.md). No affiliation with Microsoft.
