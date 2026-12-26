# SPDX-License-Identifier: GPL-3.0-only
"""Build a new catalog and an offline index, never opening the user database."""
import html
import sqlite3
import sys
from pathlib import Path

root = Path(__file__).resolve().parents[1]
output = Path(sys.argv[1]).resolve()
output.mkdir(parents=True, exist_ok=True)
dbfile = output / 'Commands.db'
if dbfile.exists():
    raise SystemExit('Use a new staging folder')
db = sqlite3.connect(dbfile)
db.executescript((root / 'catalog/commands.sql').read_text(encoding='utf8'))
assert db.execute('pragma integrity_check').fetchone() == ('ok',)
assert {x[0] for x in db.execute("select name from sqlite_master where type='table'")} == {
    'items', 'cards', 'guide14', 'steps', 'lessons15', 'aliases16', 'coverage17'}
items = list(db.execute("""select kind,name,items.fa,items.en,src,count(cmd)
from items left join guide14 using(name) left join cards on owner=name
where kind in ('CMD','PowerShell') group by kind,name order by kind,name collate nocase"""))
assert all(n and url is not None for _, _, _, _, url, n in items)
assert not db.execute("select owner,cmd from lessons15 except select owner,cmd from cards").fetchall()
esc = html.escape
page = ['''<!doctype html><html lang="fa" dir="rtl"><meta charset="utf-8">
<title>CommandAtlas · Index</title><style>body{font:16px/1.8 Tahoma,sans-serif;background:#eff5ff;color:#12294b;margin:4%}
table{width:100%;border-collapse:collapse;background:white}td,th{border:1px solid #ccd9ee;padding:10px}th{position:sticky;top:0;background:#dceaff}input{padding:10px}</style>
<h1>CommandAtlas · Alisa</h1><p>فهرست آفلاین فرمان‌ها و منابع · External documentation opens online</p>
<input id="search" placeholder="Search / جست‌وجو"> <span id="count"></span>
<table><thead><tr><th>Shell</th><th>Command</th><th>کاربرد</th><th>English</th><th>Cards</th></tr></thead><tbody>''']
for kind, name, fa, en, url, count in items:
    assert not url or url.startswith('https://learn.microsoft.com/')
    label = f'<a href="{esc(url)}">{esc(name)}</a>' if url else esc(name)
    page.append(f'<tr><td>{kind}</td><td dir="ltr">{label}</td><td>{esc(fa)}</td><td dir="ltr">{esc(en)}</td><td>{count}</td></tr>')
page.append('''</tbody></table><footer dir="ltr">Adapted material © Microsoft and contributors · CC BY 4.0 / MIT · See THIRD_PARTY.md</footer>
<script>function filter(){let n=0;for(let row of document.querySelectorAll('tbody tr')){row.hidden=!row.textContent.toLowerCase().includes(document.getElementById('search').value.toLowerCase());if(!row.hidden)n++} document.getElementById('count').textContent=n}document.getElementById('search').oninput=filter;filter()</script></html>''')
(output / 'Coverage.html').write_text('\n'.join(page),encoding='utf8')
print(len(items), 'commands,', sum(r[-1] for r in items), 'cards')
db.close()
