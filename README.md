# CommandAtlas

**Find Windows commands by task, in Persian or English.** A portable, offline reference for CMD and PowerShell by **Alisa**.

[راهنمای فارسی](README.fa.md) · [Build and contribute](CONTRIBUTING.md) · [Licensing](THIRD_PARTY.md)

![CommandAtlas showing bilingual examples for changing directories](docs/images/example.png)

## Start here

1. Open **Releases** on the repository page. Download **CommandAtlas-v1.7.2-Portable.zip** from Assets.
2. Extract the entire folder to a writable location on 64-bit Windows 10 or 11 with .NET Framework 4.8.
3. Open **CommandAtlas.exe**. No installer or admin rights are required for browsing.
4. Press **Ctrl+K**. Try **uninstall driver**, **restart print spooler**, **Get-Service** or **پاک کردن درایور**. Press **Esc** to go back.

The app displays and copies examples. It does not run them. Suggestions use local rules and synonyms. Check the target, privileges and Windows version before using a command. Some entries describe legacy or optional tools.

| Library | Entries |
| --- | ---: |
| CMD | 290 |
| PowerShell | 1,642 |
| Command cards, including syntax and checks | 9,933 |

### Review a task

The printing guide separates a running service from a stopped one. Pick one method that fits the current state. Preview and study cards explain changes before you attempt them.

![Print service walkthrough](docs/images/printing.png)

### Keep your notes private

Favorites, personal commands, preferences and notes live in **UserData.db** beside the executable, without encryption. Never share that file. To upgrade, close both versions, back it up and copy it into the newly extracted folder. Keep the new **Commands.db**. A revised example can have a different note key. Retain your backup.

## Build

From the repository root in PowerShell, run `./build.ps1 -Test`. See [build requirements](CONTRIBUTING.md). The portable ZIP appears under **out**. A working directory with test files is never a release asset.

## Support

CommandAtlas is free. Stars, reproducible issues, better examples and translations help keep it useful. Financial support is optional. There is currently no official payment link.

## License

Application and build code © 2026 Alisa, [GPL-3.0-only](LICENSE). The catalog and third-party material have [separate notices](THIRD_PARTY.md). No affiliation with Microsoft.
