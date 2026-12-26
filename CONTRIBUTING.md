# Contributing to CommandAtlas

Use public, synthetic examples. Never include a real account, company, server, private path, support transcript or a user database. Use reserved names under example.test and documentation addresses such as 192.0.2.10. Replace sensitive values before submitting an issue or a patch.

## Source build

Use an interactive Windows 10/11 x64 desktop, .NET Framework 4.8 with its built-in C# compiler, Windows PowerShell 5.1 or later and Python 3.10+ available as `python`. The catalog builder uses only Python's standard library. The Windows application itself does not require Python.

1. In PowerShell, change to the repository root.
2. Review the build script. Run `./build.ps1 -Test` under your normal account.
3. The script creates an isolated folder under **out**. It compiles the WPF app, creates Commands.db from UTF-8 SQL, generates Coverage.html, opens the catalog entries in a test window and writes screenshots into a separate test folder. It never evaluates card commands.
4. Extract **out/CommandAtlas-v1.7.2-Portable.zip** into a new folder for manual testing. Check both themes, all three language modes, search, copy and note persistence. Never package the folder after opening it.

## Editing the catalog

- **catalog/commands.sql** is the editable source of the reference. Keep related rows in items, guide14, cards and lessons15 consistent. Existing notes and favorites depend on stable owner and command text.
- Use concise Persian and English. Explain the goal and expected result, flag changes and privileges and clearly label indirect checks. Prefer safe local examples.
- Include attribution, a link and compatible license terms for external material. Do not copy complete help screens.
- Send one focused pull request with a short test description. Code contributions use GPL-3.0-only and original catalog prose uses CC BY 4.0.

## مشارکت

برای پیشنهاد فرمان، هدف، مثال ساختگی و نتیجهٔ مورد انتظار را بنویس. برای گزارش خطا، مراحل بازتولید و نسخهٔ ویندوز کافی است. خروجی واقعی شبکه، اطلاعات سازمان، فایل یادداشت یا تصویر حاوی مشخصات شخصی نفرست.
