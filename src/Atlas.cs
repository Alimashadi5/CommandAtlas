// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 Alisa
using System;
using System.Reflection;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using B = System.Windows.Controls.Button;
using T = System.Windows.Controls.TextBox;
using A = System.Windows.HorizontalAlignment;
[assembly:AssemblyTitle("CommandAtlas")]
[assembly:AssemblyCompany("Alisa")]
[assembly:AssemblyProduct("CommandAtlas")]
[assembly:AssemblyCopyright("Copyright 2026 Alisa")]
[assembly:AssemblyVersion("1.7.2.0")]
partial class Atlas : Window
{
    const string dll = "winsqlite3.dll";
    [DllImport(dll)]
    static extern int sqlite3_open16([MarshalAs(UnmanagedType.LPWStr)] string s, out IntPtr d);
    [DllImport(dll)]
    static extern int sqlite3_prepare16_v2(IntPtr d, [MarshalAs(UnmanagedType.LPWStr)] string s, int l, out IntPtr q,
                                           IntPtr tail);
    [DllImport(dll)]
    static extern int sqlite3_step(IntPtr q);
    [DllImport(dll)]
    static extern int sqlite3_finalize(IntPtr q);
    [DllImport(dll)]
    static extern IntPtr sqlite3_column_text16(IntPtr q, int i);
    [DllImport(dll)]
    static extern int sqlite3_column_count(IntPtr q);
    [DllImport(dll)]
    static extern IntPtr sqlite3_errmsg16(IntPtr d);
    IntPtr db;
    List<string[]> sql(string s)
    {
        IntPtr q;
        if (sqlite3_prepare16_v2(db, s, -1, out q, IntPtr.Zero) != 0)
            throw new Exception("Database error");
        var rows = new List<string[]>();
        try
        {
            int rc;
            while ((rc = sqlite3_step(q)) == 100)
                rows.Add(Enumerable.Range(0, sqlite3_column_count(q))
                             .Select(i => Marshal.PtrToStringUni(sqlite3_column_text16(q, i)) ?? "")
                             .ToArray());
            if (rc != 101)
                throw new Exception("Cannot save " + s + " " + Marshal.PtrToStringUni(sqlite3_errmsg16(db)) + "");
        }
        finally
        {
            sqlite3_finalize(q);
        }
        return rows;
    }
    string Q(string s)
    {
        return "'" + s.Replace("'", "''") + "'";
    }
    List<string[]> data;
    HashSet<string> stars;
    string[] kinds = { "Home", "CMD", "PowerShell", "Run", "Fix", "Keys", "Scripts", "Stars", "Mine", "Settings" };
    string[] en = { "Home",    "CMD",       "PowerShell",  "Windows Run", "Troubleshooting", "Keyboard shortcuts",
                    "Scripts", "Favorites", "My commands", "Settings" };
    string[] fa = { "خانه",
                    "CMD",
                    "PowerShell",
                    "اجرای ویندوز",
                    "عیب‌یابی",
                    "میانبرها",
                    "اسکریپت‌ها",
                    "علاقه‌مندی‌ها",
                    "دستورات من",
                    "تنظیمات" };
    string[] ico = { "⌂", "❯_", "PS", "⊞", "⚒", "⌨", "≡", "☆", "◇", "⚙" };
    int lang;
    bool dark, gui;
    string section = "Home", category = "", query = "";
    string[] current;
    Stack<string[]> history = new Stack<string[]>();
    StackPanel body, side;
    ScrollViewer scroll;
    T search;
    bool busy;
    string L(string e, string f)
    {
        return lang == 1 ? f : e;
    }
    string both(string e, string f)
    {
        return lang == 1 ? f : lang == 2 ? e : e + "    •    " + f;
    }
    Brush paint(string hex)
    {
        return (Brush) new BrushConverter().ConvertFromString(hex);
    }
    Brush ink
    {
        get {
            return paint(dark ? "#EDF4FF" : "#101C32");
        }
    }
    Brush bg
    {
        get {
            return paint(dark ? "#111B2B" : "#FFFFFF");
        }
    }
    Brush soft
    {
        get {
            return paint(dark ? "#22334A" : "#EFF5FC");
        }
    }
    Brush blue
    {
        get {
            return paint(dark ? "#7ACBFF" : "#075FD1");
        }
    }
    string label(string k)
    {
        int i = Array.IndexOf(kinds, k);
        return i < 0 ? k : L(en[i], fa[i]);
    }
    StackPanel stack(Panel p, bool line = false)
    {
        var a = new StackPanel { Orientation = line ? Orientation.Horizontal : Orientation.Vertical };
        if (p != null)
            p.Children.Add(a);
        return a;
    }
    TextBlock txt(Panel p, string s, int size = 16, bool bold = false)
    {
        var a = new TextBlock { Text = s,
                                FontSize = size,
                                Foreground = ink,
                                TextWrapping = TextWrapping.Wrap,
                                Margin = new Thickness(5, 6, 5, 6),
                                FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal };
        if (s.Length > 0 && s[0] >= 1536 && s[0] < 1800)
            a.FlowDirection = FlowDirection.RightToLeft;
        p.Children.Add(a);
        return a;
    }
    B btn(Panel p, string s, Action click, bool sel = false)
    {
        var a = new B { Content = s,
                        Foreground = sel ? Brushes.White : ink,
                        Background = sel ? paint("#0766DC") : Brushes.Transparent,
                        Padding = new Thickness(12, 9, 12, 9),
                        Margin = new Thickness(2),
                        Cursor = Cursors.Hand,
                        FontSize = 15,
                        HorizontalContentAlignment = A.Left };
        a.Click += (o, e) => click();
        p.Children.Add(a);
        return a;
    }
    T edit(Panel p, string s = "", bool multi = false)
    {
        var a = new T { Text = s,
                        Background = soft,
                        Foreground = ink,
                        CaretBrush = ink,
                        FontSize = 16,
                        Padding = new Thickness(10, 8, 10, 8),
                        BorderThickness = new Thickness(0),
                        Margin = new Thickness(4),
                        AcceptsReturn = multi,
                        TextWrapping = multi ? TextWrapping.Wrap : TextWrapping.NoWrap,
                        VerticalScrollBarVisibility = multi ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled };
        if (multi)
            a.Height = 120;
        p.Children.Add(a);
        return a;
    }
    void load()
    {
        data = sql("select * from catalog.items union all select * from mine order by 2 collate nocase");
        stars = new HashSet<string>(sql("select k from fav").Select(a => a[0]));
    }
    void save()
    {
        sql("insert or replace into prefs values(1," + lang + "," + (dark ? 1 : 0) + ")");
    }
    void shell()
    {
        busy = true;
        Background = soft;
        var root = new DockPanel { Background = soft, Margin = new Thickness(12) };
        Content = root;
        var top = new DockPanel { Margin = new Thickness(2, 0, 2, 12) };
        DockPanel.SetDock(top, Dock.Top);
        root.Children.Add(top);
        var logo = stack(top, true);
        logo.Width = 225;
        logo.Children.Add(new Image { Source = Icon, Width = 42, Height = 42 });
        txt(logo, "CommandAtlas", 21, true);
        var tools = stack(null, true);
        DockPanel.SetDock(tools, Dock.Right);
        top.Children.Add(tools);
        btn(tools, Topmost ? "◆" : "◇",
            () =>
            {
                Topmost = !Topmost;
                shell();
            })
            .ToolTip = "Always on top • همیشه بالا";
        btn(tools, new[] { "FA + EN", "فارسی", "English" }[lang],
            () =>
            {
                lang = (lang + 1) % 3;
                save();
                shell();
            })
            .ToolTip = "Change language • تغییر زبان";
        btn(tools, dark ? "☀" : "☾",
            () =>
            {
                dark = !dark;
                save();
                shell();
            })
            .FontSize = 19;
        var box = new Grid();
        top.Children.Add(box);
        search = edit(box, query);
        search.Background = bg;
        var hint = txt(box, L("⌕    Search commands…     Ctrl+K", "جست‌وجوی دستورها     Ctrl+K"));
        hint.Foreground = Brushes.SlateGray;
        hint.Margin = new Thickness(16, 10, 5, 0);
        hint.IsHitTestVisible = false;
        hint.Visibility = query == "" ? Visibility.Visible : Visibility.Hidden;
        search.TextChanged += (o, e) =>
        {
            if (busy)
                return;
            query = search.Text;
            hint.Visibility = query == "" ? Visibility.Visible : Visibility.Hidden;
            category = "";
            current = null;
            section = "Home";
            history.Clear();
            show();
        };
        side = stack(root);
        side.Width = 219;
        side.Margin = new Thickness(0, 0, 10, 0);
        scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                                    HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        body = stack(null);
        body.Margin = new Thickness(22, 16, 22, 28);
        scroll.Content = body;
        root.Children.Add(new Border { Background = bg, CornerRadius = new CornerRadius(14), Child = scroll });
        busy = false;
        show();
    }
    void nav(string k)
    {
        section = k;
        category = query = "";
        current = null;
        history.Clear();
        busy = true;
        search.Clear();
        busy = false;
        show();
    }
    void open(string[] a)
    {
        if (current != null)
            history.Push(current);
        current = a;
        gui = false;
        show();
    }
    void back()
    {
        current = history.Count > 0 ? history.Pop() : null;
        gui = false;
        show();
    }
    void show()
    {
        side.Children.Clear();
        body.Children.Clear();
        scroll.ScrollToTop();
        for (int i = 0; i < kinds.Length; i++)
        {
            string k = kinds[i];
            if (i == 7 || i == 9)
                side.Children.Add(new Separator { Margin = new Thickness(7) });
            var b = btn(side, ico[i] + "    " + label(k), () => nav(k));
            b.Height = 43;
            if ((current == null ? section : current[0]) == k)
            {
                b.Background = paint(dark ? "#223E67" : "#CEE4FF");
                b.Foreground = blue;
            }
        }
        if (current != null)
        {
            detail(current);
            return;
        }
        if (section == "Settings")
        {
            settings();
            return;
        }
        string q = norm(query);
        if (section == "Stars")
            foreach (var x in cards.Where(x => stars.Contains(id(x))).ToList())
                tile(x);
        if (q != "" && smart)
        {
            if (serviceView(q))
                return;
            var term = commandAliases.ContainsKey(q) && !byName.Keys.Any(x => norm(x) == q) ? norm(commandAliases[q])
                       : byName.Keys.Any(x => norm(x) == q)                                 ? q
                                                                                            : intent(q);
            if (q == "ایپی" || q == "ip")
            {
                foreach (var t in cards.Where(x => x[1] == "ipconfig" || x[1] == "ipconfig /all" || x[1] == "arp -a"))
                    tile(t);
                return;
            }
            var fix = data.FirstOrDefault(x => x[0] == "Fix" && x[1] == term);
            if (fix != null)
            {
                txt(body, fix[1], 23, true);
                flow(body, fix[1] == "Internet" ? "net" : fix[1] == "Slow PC" ? "slow" : "print");
                return;
            }
            var matches = cards.Where(x => norm(x[1]) == term || norm(x[0]) == term)
                              .OrderByDescending(x => norm(x[0]) == term   ? 3
                                                      : norm(x[1]) == term ? 2
                                                                           : 1)
                              .Take(5)
                              .ToArray();
            if (matches.Length > 0)
            {
                foreach (var x in matches.Take(term != q ? 1 : 3))
                    tile(x);
                if (matches[0][0].ToLowerInvariant() == term)
                {
                    var target =
                        data.FirstOrDefault(x => x[1] == matches[0][0] && (x[0] == "CMD" || x[0] == "PowerShell"));
                    if (target != null)
                        btn(body,
                            L("All examples and details", "همه مثال‌ها و جزئیات") + "   →   " +
                                target[1],
                            () => open(target))
                            .Foreground = blue;
                }
                if (term != q || matches.Any(x => norm(x[0]) == term || norm(x[1]) == term))
                    q = norm(matches[0][0]);
            }
            else
                q = term;
        }
        var tokens = smart && q != "" ? SearchTerms(query).Distinct().Take(16).ToArray() : new string[0];
        if (tokens.Length > 1)
        {
            var recognized = tokens.Where(t => searchWeights.Values.Any(m => m.ContainsKey(t))).ToArray();
            if (recognized.Length >= 2)
                tokens = recognized;
        }
        var list =
            data.Where(a => section == "Home" || (section == "Stars" ? stars.Contains(key(a)) : a[0] == section))
                .Select(a => new {
                    item = a,
                    score = q == "" ? 1
                                    : Math.Max(smart ? RankResult(a, tokens, q) : 0,
                                               norm(a[1]) == q                                                  ? 10000
                                               : norm(a[1]).StartsWith(q)                                       ? 78
                                               : norm(string.Join(" ", a.Take(7))).Contains(q)                  ? 44
                                               : searchIndex.ContainsKey(a[1]) && searchIndex[a[1]].Contains(q) ? 32
                                                                                                                : 0)
                })
                .Where(a => a.score > 0)
                .OrderByDescending(a => a.score)
                .ThenBy(a => a.item[1])
                .Select(a => a.item)
                .ToList();
        if (smart && q != "" && q == norm(query) && tokens.Length >= 2 && list.Count > 0 &&
            !byName.Keys.Any(k => norm(k) == q))
        {
            foreach (var a in list.Where(x => byName.ContainsKey(x[1]) && RankResult(x, tokens, q) >= 48).Take(3))
            {
                var match = byName[a[1]]
                                .OrderByDescending(c => SearchTerms(c[3] + " " + c[2]).Intersect(tokens).Count() +
                                                        (c[4].EndsWith("17") ? 3
                                                         : c[4] == "read15"  ? 0.2
                                                                             : 0))
                                .First();
                tile(match);
                btn(body, a[1] + "  ·  " + L("Details", "جزئیات"), () => open(a)).Foreground = blue;
            }
        }

        if (section == "Home" && q == "" && category == "")
        {
            txt(body, L("Quick access", "دسترسی سریع"), 28, true);
            var quick = new WrapPanel();
            body.Children.Add(quick);
            foreach (var n in new[] { "ping", "ipconfig", "Get-Process", "systeminfo", "dir", "SystemReport.bat" })
            {
                var a = data.First(x => x[1] == n && x[0] != "Mine");
                btn(quick, n, () => open(a), n == "ping").Background = n == "ping" ? paint("#0766DC") : soft;
            }
            if (track)
            {
                var rec = sql("select k from recent order by rowid desc")
                              .Select(r => cards.FirstOrDefault(x => id(x) == r[0]))
                              .Where(x => x != null)
                              .ToList();
                if (rec.Count > 0)
                {
                    txt(body, L("Recently copied", "کپی‌های اخیر"), 17, true);
                    var wp = new WrapPanel();
                    body.Children.Add(wp);
                    foreach (var x in rec)
                        btn(wp, x[1],
                            () =>
                            { search.Text = x[1]; })
                            .Background = soft;
                }
            }
            txt(body, L("Browse by category", "دسته‌بندی‌ها"), 21, true);
        }
        else
            txt(body, (q == "" ? label(section) : L("Search", "جست‌وجو")), 24, true);
        if (section == "Mine")
            btn(body, L("+  New command", "+  دستور جدید"), () => form(null), true);
        var cats = new WrapPanel();
        body.Children.Add(cats);
        if (category != "")
            btn(cats, L("All", "همه"),
                () =>
                {
                    category = "";
                    show();
                });
        foreach (var c in list.Select(a => a[2]).Distinct().OrderBy(x => x))
        {
            var b = btn(cats, lang == 0 ? c : c.Split('•') [lang == 1 ? 1 : 0].Trim(),
                        () =>
                        {
                            category = c;
                            show();
                        },
                        category == c);
            if (c != category)
                b.Background = soft;
        }
        var items = list.Where(a => category == "" || a[2] == category).ToArray();
        txt(body, L("Results", "نتایج") + "   " + items.Length, 17, true);
        page(items, 0);
    }
    string norm(string s)
    {
        return s.ToLowerInvariant()
            .Replace("ي", "ی")
            .Replace("ك", "ک")
            .Replace(" ", "")
            .Replace("\u200c", "")
            .Replace("آ", "ا")
            .Replace("پینگ", "ping");
    }
    string key(string[] a)
    {
        return a[0] + "/" + a[1];
    }
    void rowRelated(string[] r, string[] target, int i)
    {
        row(r, i, "", target);
    }
    void row(string[] a, int i, string heading, string[] target = null)
    {
        bool head = a == null;
        var b = btn(body, "",
                    () =>
                    {
                        if (!head)
                            open(target ?? a);
                    });
        b.Padding = new Thickness(0);
        b.Margin = new Thickness(0);
        b.HorizontalContentAlignment = A.Stretch;
        b.Focusable = !head;
        b.IsHitTestVisible = !head;
        var g = new Grid();
        b.Content = g;
        g.Background = head ? paint(dark ? "#304963" : "#DCEBFE") : i % 2 == 0 ? bg : soft;
        Action<string, bool, double> cell = (s, rtl, width) =>
        {
            int j = g.ColumnDefinitions.Count;
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(width, GridUnitType.Star) });
            var box = new Border { BorderBrush = paint(dark ? "#41536A" : "#D6E1EE"),
                                   BorderThickness = new Thickness(j == 0 ? 1 : 0, head ? 1 : 0, 1, 1),
                                   Padding = new Thickness(8, 5, 8, 5) };
            var t = new TextBlock { Text = s,
                                    Foreground = j == 0 && !head ? blue : ink,
                                    FontSize = 15,
                                    FontWeight = head || j == 0 ? FontWeights.SemiBold : FontWeights.Normal,
                                    TextWrapping = TextWrapping.Wrap,
                                    FlowDirection = rtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
                                    VerticalAlignment = VerticalAlignment.Center,
                                    LineHeight = 23 };
            box.Child = t;
            Grid.SetColumn(box, j);
            g.Children.Add(box);
        };
        cell(head ? heading : a[1], head && lang == 1, 0.84);
        if (lang != 1)
            cell(head ? "English" : a[4], false, 1);
        if (lang != 2)
            cell(head ? "فارسی" : a[3], true, 1);
        if (!head)
        {
            var color = g.Background;
            b.MouseEnter += (o, e) => g.Background = paint(dark ? "#294973" : "#D7E9FF");
            b.MouseLeave += (o, e) => g.Background = color;
        }
    }
    void pair(Panel p, string e, string f, bool title = false)
    {
        var g = new Grid { Margin = new Thickness(1, 2, 1, 2) };
        p.Children.Add(g);
        if (lang != 1)
            g.ColumnDefinitions.Add(new ColumnDefinition());
        if (lang != 2)
            g.ColumnDefinitions.Add(new ColumnDefinition());
        if (lang != 1)
        {
            var t = txt(g, e, title ? 17 : 15, title);
            t.LineHeight = 24;
            if (title)
                t.Foreground = blue;
        }
        if (lang != 2)
        {
            var t = txt(g, f, title ? 17 : 15, title);
            t.FlowDirection = FlowDirection.RightToLeft;
            t.LineHeight = 24;
            if (title)
                t.Foreground = blue;
            Grid.SetColumn(t, lang == 0 ? 1 : 0);
        }
    }
    StackPanel card(string e, string f)
    {
        var p = stack(null);
        body.Children.Add(new Border { Child = p, CornerRadius = new CornerRadius(10),
                                       Margin = new Thickness(3, 6, 3, 6), Padding = new Thickness(12, 5, 12, 8),
                                       Background = soft });
        pair(p, e, f, true);
        return p;
    }
    void settings()
    {
        options();
        pair(body, "Settings", "تنظیمات", true);
        var p = card("Language", "زبان نمایش");
        var h = stack(p, true);
        for (int i = 0; i < 3; i++)
        {
            int j = i;
            btn(h, new[] { "FA + EN", "فارسی", "English" }[i],
                () =>
                {
                    lang = j;
                    save();
                    shell();
                },
                lang == i);
        }
        p = card("Appearance", "ظاهر برنامه");
        h = stack(p, true);
        btn(h, L("Light", "روشن"),
            () =>
            {
                dark = false;
                save();
                shell();
            },
            !dark);
        btn(h, L("Dark", "تیره"),
            () =>
            {
                dark = true;
                save();
                shell();
            },
            dark);
        p = card("Offline update", "به‌روزرسانی آفلاین");
        pair(p, "1. Close CommandAtlas and back up UserData.db.",
             "۱. برنامه را ببندید و از فایل UserData.db کپی بگیرید.");
        pair(p, "2. Replace Commands.db with a compatible copy from a trusted source.",
             "۲. فایل Commands.db را با نسخهٔ سازگار از منبع معتبر جایگزین کنید.");
        pair(p, "3. Keep UserData.db for your favorites and saved commands.",
             "۳. فایل UserData.db را نگه دارید تا علاقه‌مندی‌ها و دستورات شخصی حفظ " +
             "شوند.");
        p = card("CommandAtlas  1.7.2   ·   Portable   ·   Alisa", "دربارهٔ برنامه");
        pair(p, "Created by Alisa · GPL-3.0-only. Commands vary by Windows edition and installed modules.",
             "سازنده Alisa · مجوز کد GPL-3.0-only. دستورات در دسترس به نسخهٔ ویندوز و ماژول‌های نصب‌شده بستگی " +
             "دارند.");
    }
    void guide(string n)
    {
        int i = 0;
        Action<string, string, string, string, string, string> step = (e, f, env, cmd, enote, fnote) =>
        {
            i++;
            var p = card(i + ".  " + e, i + " ‌ـ " + f);
            if (cmd != "")
            {
                txt(p, env, 14, true);
                code(p, () => cmd);
            }
            pair(p, enote, fnote);
        };
        if (n == "Slow PC")
        {
            step("Find the bottleneck", "پیدا کردن علت کندی", "Win + R", "taskmgr",
                 "In Processes, sort by CPU, Memory and Disk in turn. Watch for a minute. If one app stays high, " +
                 "save your work, close that app normally and compare responsiveness.",
                 "در تب Processes به‌ترتیب روی ستون‌های CPU، Memory و Disk کلیک کنید. یک دقیقه صبر کنید. اگر یک " +
                 "برنامه همواره بالای فهرست بود، کارتان را ذخیره کنید، آن برنامه را عادی ببندید و سرعت را دوباره " +
                 "بسنجید.");
            step("Check memory use", "شناسایی برنامه‌های پرمصرف", "PowerShell",
                 "Get-Process | Sort-Object WorkingSet64 -Descending | Select-Object -First 5 Name, Id, " +
                 "@{Name='MB';Expression={[math]::Round($_.WorkingSet64 / 1MB)}}",
                 "The list shows five processes with the largest working sets in MB. If memory is nearly full, close " +
                 "unused tabs or restart the affected app. Leave system processes running.",
                 "پنج پردازش با بیشترین حافظهٔ در حال استفاده را به مگابایت می‌بینید. اگر حافظه تقریباً پر است، " +
                 "تب‌های اضافی را ببندید یا برنامهٔ پرمصرف را دوباره باز کنید. پردازش‌های سیستمی را " +
                 "نبندید.");
            step("Check disk activity", "بررسی فعالیت دیسک", "Win + R", "resmon",
                 "On Disk, sort by Total (B/sec). If a known update is busy, let it finish. If the disk stays busy, " +
                 "check free space below.",
                 "در تب Disk، ستون Total (B/sec) را نزولی مرتب کنید. اگر ویندوز مشغول به‌روزرسانی است تا پایان آن " +
                 "صبر کنید. اگر مصرف دیسک همچنان بالاست، فضای آزاد را بررسی کنید.");
            step("Check free space", "بررسی فضای آزاد", "PowerShell",
                 "Get-PSDrive -PSProvider FileSystem | Select-Object Name, " +
                 "@{Name='FreeGB';Expression={[math]::Round($_.Free / 1GB,1)}}",
                 "FreeGB is free space in GB. If the Windows drive is almost full, review Settings → System → " +
                 "Storage and clear only unneeded files. Repeat step 1 under the same workload.",
                 "ستون FreeGB فضای آزاد هر درایو را به گیگابایت نشان می‌دهد. اگر درایو ویندوز نزدیک به پر شدن است، " +
                 "در تنظیمات بخش System و سپس Storage فقط فایل‌های غیرضروری را پاک کنید. مرحلهٔ اول را با همان " +
                 "برنامه‌ها تکرار کنید.");
            step("If startup is slow", "اگر شروع ویندوز کند است", "Win + R", "ms-settings:startupapps",
                 "Disable one optional app you recognize. Save work and restart. If startup time does not improve, " +
                 "restore the setting.",
                 "اجرای خودکار یک برنامهٔ غیرضروری و آشنا را خاموش کنید. پس از ذخیرهٔ کارها سیستم را دوباره " +
                 "راه‌اندازی کنید. اگر زمان شروع بهتر نشد، تنظیم را " +
                 "برگردانید.");
        }
        if (n == "Internet")
        {
            step(
                "Check the active adapter", "بررسی اتصال فعال", "CMD", "ipconfig",
                "Find IPv4 Address and Default Gateway. If disconnected, reconnect Wi-Fi or check the cable. A " +
                "169.254 address often indicates missing DHCP configuration. Reconnect and check again.",
                "آدرس IPv4 و دروازهٔ پیش‌فرض را پیدا کنید. اگر اتصال قطع است، وای‌فای یا کابل را بررسی کنید. شروع " +
                "آدرس با 169.254 معمولاً نشانهٔ دریافت نشدن آدرس از روتر است. دوباره وصل شوید و خروجی را بررسی کنید.");
            step("Test the router", "آزمایش روتر", "CMD", "ping -n 4 192.0.2.1",
                 "Replace the example address with your Default Gateway. Replies show local connectivity. On " +
                 "timeout, check another device too. Some routers block ping.",
                 "آدرس نمونه را با مقدار Default Gateway خودتان جایگزین کنید. پاسخ یعنی روتر در دسترس است. در صورت " +
                 "وقفه، اتصال دستگاه دیگری را هم بررسی کنید. بعضی روترها پینگ را مسدود " +
                 "می‌کنند.");
            step("Test external access", "آزمایش دسترسی بیرونی", "PowerShell",
                 "Test-NetConnection example.com -Port 443",
                 "TcpTestSucceeded = True confirms this connection. If False on multiple devices, check the router’s " +
                 "internet status and contact your provider if needed.",
                 "مقدار True برای TcpTestSucceeded یعنی ارتباط با این مقصد برقرار است. اگر روی چند دستگاه نتیجه " +
                 "False بود، وضعیت اینترنت مودم را بررسی کنید و در صورت نیاز با پشتیبانی تماس بگیرید.");
            step("Test DNS", "بررسی تبدیل نام", "CMD", "nslookup example.com",
                 "An address under the domain indicates success. If lookup fails while step 3 works, check the DNS " +
                 "settings with your network provider. If it succeeds, test another browser.",
                 "نمایش آدرس زیر نام دامنه نشانهٔ موفقیت است. اگر مرحلهٔ قبل موفق بود اما اینجا خطا گرفتید، تنظیمات " +
                 "DNS را با پشتیبانی شبکه بررسی کنید. در صورت موفقیت، مرورگر دیگری را امتحان کنید.");
        }
        if (n == "Printing")
        {
            step("Check the queue", "بررسی صف چاپ", "Win + R", "ms-settings:printers",
                 "Select your printer and open the queue. Check power, paper and connection. Resume a paused queue, " +
                 "then try a test page.",
                 "چاپگر را انتخاب و صف چاپ را باز کنید. برق، کاغذ و اتصال را بررسی کنید. اگر صف متوقف شده آن را " +
                 "ادامه دهید و یک صفحهٔ آزمایشی چاپ کنید.");
            step("Check the print service", "بررسی سرویس چاپ", "PowerShell", "Get-Service -Name Spooler",
                 "Running means the service is active. If Stopped, follow step 3. Otherwise skip to step 4.",
                 "وضعیت Running یعنی سرویس فعال است و می‌توانید به مرحلهٔ چهار بروید. اگر Stopped بود مرحلهٔ سوم را " +
                 "انجام دهید.");
            step("Start a stopped service", "فعال کردن سرویس متوقف‌شده",
                 "PowerShell · Administrator", "Start-Service -Name Spooler",
                 "Run only if stopped and you administer the device. Repeat step 2. If it stops again, record the " +
                 "error for support.",
                 "فقط اگر سرویس متوقف است و مجوز مدیریت دارید اجرا کنید. مرحلهٔ دوم را تکرار کنید. اگر سرویس دوباره " +
                 "متوقف شد خطا را برای پشتیبانی ثبت کنید.");
            step("Verify the printer", "بررسی شناسایی چاپگر", "PowerShell",
                 "Get-Printer | Select-Object Name, PrinterStatus, PortName",
                 "If missing, add the printer in Settings. If offline, reconnect it. Print a test page to confirm " +
                 "recovery.",
                 "اگر نام چاپگر نیست، از تنظیمات آن را اضافه کنید. اگر آفلاین است، اتصال را دوباره برقرار کنید. برای " +
                 "اطمینان یک صفحهٔ آزمایشی چاپ کنید.");
        }
        if (n == "Windows repair")
        {
            step("Check the component store", "بررسی سلامت اجزای ویندوز", "CMD · Administrator",
                 "DISM /Online /Cleanup-Image /ScanHealth",
                 "Wait for completion. If healthy, skip to step 3. If repairable, back up your files before step 2. " +
                 "If not repairable, contact support.",
                 "تا پایان بررسی صبر کنید. اگر سالم بود به مرحلهٔ سوم بروید. اگر قابل تعمیر بود، پیش از مرحلهٔ دوم از " +
                 "فایل‌ها پشتیبان بگیرید. اگر قابل تعمیر نبود با پشتیبانی تماس " +
                 "بگیرید.");
            step("Repair the component store", "ترمیم اجزای آسیب‌دیده", "CMD · Administrator",
                 "DISM /Online /Cleanup-Image /RestoreHealth",
                 "This modifies Windows and may use Windows Update. Continue after success. If source files are " +
                 "missing, record the error and request a matching repair source.",
                 "این دستور ویندوز را تغییر می‌دهد و ممکن است از اینترنت استفاده کند. در صورت موفقیت ادامه دهید. " +
                 "اگر فایل منبع پیدا نشد، کد خطا را یادداشت و منبع تعمیر سازگار تهیه کنید.");
            step("Verify protected files", "بررسی فایل‌های محافظت‌شده", "CMD · Administrator",
                 "sfc /verifyonly",
                 "No integrity violations means no file repair is needed. If violations are found, continue.",
                 "اگر نقض یکپارچگی گزارش نشد نیازی به تعمیر فایل‌ها نیست. در صورت مشاهدهٔ خرابی ادامه " +
                 "دهید.");
            step("Repair and recheck", "ترمیم و بررسی مجدد", "CMD · Administrator", "sfc /scannow",
                 "This replaces damaged system files. After repair, save work, restart and repeat step 3. If files " +
                 "remain damaged, share the error with support.",
                 "این دستور فایل‌های سیستمی خراب را جایگزین می‌کند. پس از تعمیر، کارتان را ذخیره و سیستم را " +
                 "دوباره راه‌اندازی کنید. مرحلهٔ سوم را تکرار کنید. اگر خرابی باقی ماند خطا را به پشتیبانی " +
                 "بدهید.");
        }
    }

    void page(string[][] items, int start)
    {
        if (start == 0)
            row(null, 0,
                section == "Keys"  ? L("Shortcut", "میانبر")
                : section == "Fix" ? L("Issue", "مشکل")
                                   : L("Name", "نام"));
        int idx = start;
        foreach (var a in items.Skip(start).Take(35))
            row(a, idx++, "");
        if (items.Length > start + 35)
        {
            B more = null;
            more = btn(body, L("More…", "بیشتر"),
                       () =>
                       {
                           body.Children.Remove(more);
                           page(items, start + 35);
                       });
        }
    }
    void code(Panel p, Func<string> value)
    {
        var d = new DockPanel { Background = paint("#1D304D"), Margin = new Thickness(4, 10, 4, 8) };
        p.Children.Add(d);
        var b = btn(d, L("▢  Copy", "کپی"),
                    () =>
                    {});
        b.Foreground = Brushes.White;
        DockPanel.SetDock(b, Dock.Right);
        var t = edit(d, value(), true);
        t.IsReadOnly = true;
        t.FontFamily = new FontFamily("Consolas");
        t.Background = Brushes.Transparent;
        t.Foreground = Brushes.White;
        t.Height = double.NaN;
        t.MaxHeight = 320;
        b.Click += (o, e) =>
        {
            try
            {
                Clipboard.SetText(t.Text);
                b.Content = "✓";
            }
            catch
            {
                b.Content = "Retry";
            }
        };
    }
    List<string[]> cards, steps;
    bool focus = true, track = true, smart = true;
    void prefs()
    {
        sql("insert or replace into options values(1," + (focus ? 1 : 0) + "," + (track ? 1 : 0) + "," +
            (smart ? 1 : 0) + ")");
    }
    string id(string[] a)
    {
        return "card/" + a[0] + "/" + a[1];
    }
    Dictionary<string, string[]> guides;
    Dictionary<string, List<string[]>> byName;
    Dictionary<string, string> searchIndex;
    string tag(string mode)
    {
        switch (mode)
        {
        case "direct17":
            return L("Example", "مثال");
        case "lab17":
            return L("Study only", "فقط مطالعه");
        case "related17":
            return L("Related check", "بررسی مرتبط");
        case "preview17":
            return "WhatIf";
        case "read15":
            return L("Example", "مثال");
        case "lab15":
            return L("Study only", "فقط مطالعه");
        case "preview15":
            return "WhatIf";
        case "check15":
            return L("Pre-check", "بررسی اولیه");
        case "template":
            return L("Input template", "الگوی ورودی");
        case "syntax":
            return L("Syntax only", "فقط ساختار");
        case "protected":
            return L("High impact", "پرخطر");
        case "change":
            return L("Changes state", "تغییر وضعیت");
        case "batch":
            return "BAT";
        case "diskpart":
            return "DISKPART";
        case "pattern":
            return L("Adapted sample", "نمونه آموزشی");
        case "before":
            return L("Check first", "بررسی اولیه");
        case "help":
            return L("Help", "راهنما");
        case "inspect":
            return L("Inspect", "بررسی");
        default:
            return L("Example", "مثال");
        }
    }
    Expander fold(Panel p, string e, string f)
    {
        var exp = new Expander { Header = L(e, f), Foreground = blue, FontSize = 16, FontWeight = FontWeights.SemiBold,
                                 Margin = new Thickness(5, 9, 5, 8) };
        p.Children.Add(exp);
        return exp;
    }
    void ShowGuide(string[] a)
    {
        var g = guides[a[1]];
        var panel = stack(null);
        var ex = fold(body, "Result, notes & troubleshooting", "نتیجه، نکته و رفع خطا");
        ex.Content = panel;
        if (g[4] != "" && (lang != 2 || !g[4].Any(ch => ch >= 1536 && ch <= 1791)))
        {
            var label = g[4].StartsWith("Output type:")  ? L("Documented output type", "نوع خروجی مستند")
                        : g[4].StartsWith("Get-Command") ? L("Module lookup", "شناسایی ماژول")
                                                         : L("Illustrative result", "نمونه نتیجه");
            txt(panel, label, 15, true).Foreground = blue;
            var x = txt(panel, g[4], 15);
            x.Background = soft;
            x.Padding = new Thickness(9);
            x.LineHeight = 25;
        }
        if (lang != 2)
            foreach (var t in new[] { g[3], g[5] })
            {
                var x = txt(panel, t, 15);
                x.FlowDirection = FlowDirection.RightToLeft;
                x.LineHeight = 25;
            }
        if (lang != 1)
            txt(panel,
                a[0] == "CMD" ? "Check the target path and access rights. Enter CMD commands in Command Prompt."
                              : "If the command is missing, check module availability. For binding errors, check " +
                                "parameter sets and types.",
                14);
        if (a[0] == "PowerShell" && a[7] != "")
        {
            var sub = fold(panel, "Example of local syntax", "نمونه خروجی بررسی ساختار");
            var box = stack(null);
            sub.Content = box;
            code(box, () => "Get-Command " + a[1] + " -Syntax");
            txt(box, a[7].Split((char)10)[0], 14).FontFamily = new FontFamily("Consolas");
            pair(box, "One local form. Brackets denote optional parts and angle brackets indicate types.",
                 "یک حالت محلی. کروشه بخش اختیاری است و علامت زاویه‌دار نوع ورودی را مشخص " +
                 "می‌کند.");
        }
        if (g[6] != "" && (lang != 2 || a[0] == "PowerShell"))
        {
            var po = fold(body, "Options & input types", "گزینه‌ها و نوع ورودی");
            po.Expanded += (o, e) =>
            {
                if (po.Content != null)
                    return;
                var p = stack(null);
                po.Content = p;
                int i = 0;
                foreach (var line in g[6].Split('\n'))
                {
                    var bits = line.Split(new[] { "    " }, 2, StringSplitOptions.None);
                    var grid = new Grid { Background = i++ % 2 == 0 ? soft : bg, Margin = new Thickness(4, 1, 4, 1) };
                    p.Children.Add(grid);
                    grid.ColumnDefinitions.Add(
                        new ColumnDefinition { Width = new GridLength(0.42, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition());
                    var t = txt(grid, bits[0], 15, true);
                    t.Foreground = blue;
                    t.Padding = new Thickness(6);
                    t.LineHeight = 22;
                    if (bits.Length > 1)
                    {
                        var val = txt(grid, bits[1], 15);
                        Grid.SetColumn(val, 1);
                        val.Padding = new Thickness(6);
                        val.LineHeight = 22;
                    }
                }
            };
        }
        var src = fold(body, "Source and compatibility", "منبع و سازگاری");
        var sp = stack(null);
        src.Content = sp;
        pair(sp, "Local Windows inventory. Check the installed version before using an example.",
             "فهرست محلی ویندوز. نسخهٔ نصب‌شده و مقادیر نمونه را پیش از استفاده بررسی " +
             "کن.");
        if (g[1] != "")
        {
            txt(sp, "Microsoft Learn  ·  Microsoft and contributors", 14, true);
            var url = edit(sp, g[1], true);
            url.IsReadOnly = true;
            url.Height = double.NaN;
            url.FontSize = 14;
        }
        else
            pair(sp, "Local syntax only. No linked article.", "فقط مرجع محلی در دسترس است.");
    }
    Dictionary<string, string> lessons;
    void LoadCatalog()
    {
        lessons = sql("select owner,cmd,why from catalog.lessons15")
                      .ToDictionary(z => "card/" + z[0] + "/" + z[1], z => z[2]);
        guides = sql("select * from catalog.guide14").ToDictionary(x => x[0]);
        cards = sql("select * from catalog.cards order by case mode when 'service171' then -3 when 'direct17' then " +
                    "-2 when 'lab17' then -2 when 'preview17' then -2 when 'related17' then -1 when 'read15' then 0 " +
                    "when 'check15' then 0 when 'lab15' then 0 when 'preview15' then 0 when 'example' then 1 when " +
                    "'before' then 2 when 'pattern' then 3 when 'change' then 4 when 'protected' then 7 when 'help' " +
                    "then 8 when 'inspect' then 6 else 5 end,rowid");
        byName = cards.GroupBy(a => a[0]).ToDictionary(g => g.Key, g => g.ToList());
        searchIndex = guides.Keys.ToDictionary(
            k => k, k => norm(guides[k][7] + " " + string.Join(" ", byName[k].Select(x => x[3] + " " + x[2]))));
    }

    void chip(Panel host, string label, int ix, string hint)
    {
        var fills = dark ? new[] { "#133958", "#392756", "#533420", "#432A3B", "#15493B", "#2C405B" }
                         : new[] { "#DAECFF", "#EAE2FF", "#FFF0D6", "#FFE1E4", "#D4F3E5", "#DFE9F5" };
        var colors = dark ? new[] { "#A1D5FF", "#D6BBFF", "#FFD594", "#FFB1BD", "#A1F0D3", "#CEE0FD" }
                          : new[] { "#0752A1", "#57339F", "#824700", "#A32238", "#006342", "#314A69" };
        var t = new TextBlock { Text = label, Foreground = paint(colors[ix]), FontSize = 12,
                                FontWeight = FontWeights.SemiBold,
                                FlowDirection = label.Any(x => x >= 1536 && x <= 1791) ? FlowDirection.RightToLeft
                                                                                       : FlowDirection.LeftToRight };
        host.Children.Add(new Border { CornerRadius = new CornerRadius(6), Background = paint(fills[ix]),
                                       Padding = new Thickness(7, 2, 7, 3), Child = t,
                                       Margin = new Thickness(2, 3, 3, 2), ToolTip = hint });
    }
    void tile(string[] a)
    {
        string k = id(a), n = a[0], cmd = a[1];
        var p = stack(null);
        body.Children.Add(new Border { Child = p, Background = soft, CornerRadius = new CornerRadius(9),
                                       Margin = new Thickness(3, 4, 3, 4), Padding = new Thickness(9, 3, 9, 3) });
        string mode = a[4];
        if (mode == "service171")
            mode = "change";
        bool related17 = mode == "related17";
        if (mode == "lab17")
            mode = "lab15";
        else if (mode == "preview17")
            mode = "preview15";
        else if (mode == "direct17")
            mode = "read15";
        bool study = new[] { "protected", "pattern", "syntax", "template", "lab15", "preview15" }.Contains(mode);
        var labels = new WrapPanel();
        p.Children.Add(labels);
        bool ps = data.Any(entry => entry[0] == "PowerShell" && entry[1] == n);
        chip(labels,
             mode == "diskpart" ? "DISKPART"
             : mode == "batch"  ? "BAT"
             : ps               ? "PS"
                                : "CMD",
             ps ? 1 : 0, ps ? "PowerShell" : "Windows Command Prompt");
        if (mode != "example" && mode != "read15" && mode != "batch" && mode != "diskpart")
            chip(labels, tag(mode),
                 mode == "protected"                   ? 3
                 : mode == "change" || mode == "lab15" ? 2
                                                       : 5,
                 L("Card type", "نوع کارت"));
        if (guides.ContainsKey(n) && guides[n][2] == "Admin" && mode != "inspect" && mode != "help")
            chip(labels, "Admin", 2, L("Administrator access", "دسترسی مدیر سیستم"));
        if (mode == "lab15" || mode == "change" || mode == "protected" || mode == "pattern" || mode == "template" ||
            mode == "syntax" || mode == "preview15")
        {
            chip(labels, L("⚠ Review", "⚠ احتیاط"), 3,
                 L("Review target and side effects before use", "مقصد و تأثیر دستور را بررسی کن"));
        }
        if (mode == "protected")
            pair(p, "Risk of data loss or interruption.", "احتمال حذف داده یا اختلال در کار سیستم.");
        else if (mode == "preview15" || mode == "pattern" && cmd.EndsWith("-WhatIf"))
            pair(p, "Keep -WhatIf in place.", "گزینهٔ ‎-WhatIf را حذف نکن.");
        else if (mode == "lab15" || study)
            pair(p, L("Illustration only. Review all inputs.", ""), "نمونه آموزشی است. ورودی و اثر تغییر را بررسی کن.");
        else if (a[4] == "service171")
            pair(p, "Admin · Printing pauses briefly. Check active jobs first.",
                 "دسترسی مدیر لازم است. اول کارهای چاپ را بررسی کن؛ چاپ موقتاً قطع " +
                 "می‌شود.");
        else if (mode == "change")
            pair(p, "Check target before copying.", "پیش از کپی مقصد را بررسی کن.");
        var d = new DockPanel();
        p.Children.Add(d);
        string note = sql("select v from notes where k=" + Q(k)).Select(x => x[0]).FirstOrDefault() ?? "";
        var ed = edit(p, note, true);
        ed.Visibility = Visibility.Collapsed;
        ed.Height = 76;
        ed.ToolTip = L("Personal note • auto-saved", "یادداشت شخصی با ذخیره خودکار");
        var icons = stack(null, true);
        DockPanel.SetDock(icons, Dock.Right);
        d.Children.Add(icons);
        var noteB = btn(icons, note == "" ? "✎" : "✎ •",
                        () =>
                        {
                            ed.Visibility =
                                ed.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
                            ed.Focus();
                        });
        noteB.ToolTip = ed.ToolTip;
        noteB.Foreground = blue;
        noteB.FontSize = 19;
        noteB.Padding = new Thickness(9, 3, 9, 3);
        ed.Tag = "PersonalNote";
        ed.FlowDirection = lang == 2 ? FlowDirection.LeftToRight : FlowDirection.RightToLeft;
        ed.TextChanged += (o, e) =>
        {
            sql("insert or replace into notes values(" + Q(k) + "," + Q(ed.Text) + ")");
            noteB.Content = ed.Text == "" ? "✎" : "✎ •";
        };
        B fav = null;
        fav = btn(icons, stars.Contains(k) ? "★" : "☆",
                  () =>
                  {
                      bool f = stars.Contains(k);
                      sql(f ? "delete from fav where k=" + Q(k) : "insert into fav values(" + Q(k) + ")");
                      if (f)
                          stars.Remove(k);
                      else
                          stars.Add(k);
                      fav.Content = f ? "☆" : "★";
                      if (section == "Stars" && current == null)
                          show();
                  });
        fav.Foreground = blue;
        fav.FontSize = 20;
        fav.Padding = new Thickness(9, 3, 9, 3);
        fav.ToolTip = L("Favorite card", "کارت موردعلاقه");
        var box = edit(d, cmd);
        box.FontFamily = new FontFamily("Consolas");
        box.Foreground = blue;
        box.FontWeight = FontWeights.Bold;
        box.ToolTip = L("Edit before copying", "قبل از کپی تغییر بده");
        box.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        B copy = null;
        copy = btn(
            icons, L("Copy", "کپی"),
            () =>
            {
                if (box.Text.Trim() == "")
                    return;
                try
                {
                    Clipboard.SetText(box.Text);
                    copy.Content = "✓";
                }
                catch
                {
                    copy.Content = "Retry";
                    return;
                }
                if (track)
                {
                    sql("insert or replace into recent values(" + Q(k) + ")");
                    sql("delete from recent where rowid not in (select rowid from recent order by rowid desc limit 5)");
                }
            },
            true);
        if (study)
        {
            copy.Visibility = Visibility.Collapsed;
            box.IsReadOnly = true;
        }
        box.TextWrapping = TextWrapping.Wrap;
        box.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        box.MinHeight = 42;
        box.MaxHeight = 170;
        box.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        box.TextChanged += (o, e) => copy.Content = L("Copy", "کپی");
        pair(p, a[2], a[3]);
        if (lessons.ContainsKey(k) && lang != 2)
        {
            var explain =
                fold(p, related17 ? "Walkthrough  ·  راهنمای مرحله‌ای" : "Reading the result  ·  نکته",
                     related17 ? "راهنمای مرحله‌ای و نتیجه" : "نکته و تفسیر");
            var t = new TextBlock { Text = lessons[k],
                                    Foreground = ink,
                                    FontSize = 15,
                                    LineHeight = 24,
                                    FlowDirection = FlowDirection.RightToLeft,
                                    TextWrapping = TextWrapping.Wrap,
                                    Padding = new Thickness(5) };
            explain.Content = t;
            explain.FontSize = 13;
            explain.Margin = new Thickness(4, 0, 4, 4);
        }
    }
    void options()
    {
        var p = card("Reading & search", "خواندن و جست‌وجو");
        var w = new WrapPanel();
        p.Children.Add(w);
        btn(w, L("Focus", "تمرکز"),
            () =>
            {
                focus = !focus;
                prefs();
                show();
            },
            focus);
        btn(w, L("Smart search", "جست‌وجوی هوشمند"),
            () =>
            {
                smart = !smart;
                prefs();
                show();
            },
            smart);
        btn(w, L("Recent cards", "تاریخچه کارت‌ها"),
            () =>
            {
                track = !track;
                prefs();
                if (!track)
                    sql("delete from recent");
                show();
            },
            track);
        btn(w, L("Clear history", "پاک کردن تاریخچه"),
            () =>
            {
                sql("delete from recent");
                show();
            });
    }
    Dictionary<string, string> synonyms = new Dictionary<string, string>();
    Dictionary<string, Dictionary<string, int>> searchWeights = new Dictionary<string, Dictionary<string, int>>();
    string NormalizeQuery(string s)
    {
        s = s.Replace("ي", "ی").Replace("ك", "ک").Replace("آ", "ا").Replace("‌", " ").ToLowerInvariant();
        return System.Text.RegularExpressions.Regex.Replace(s, @"[\u064b-\u065fـ]", "")
            .Replace("پاک کردن", "حذف")
            .Replace("پاکسازی", "حذف")
            .Replace("پاک سازی", "حذف")
            .Replace("ان اینستال", "حذف")
            .Replace("ان‌اینستال", "حذف")
            .Replace("راه اندازی مجدد", "ریستارت")
            .Replace("راه اندازی", "شروع")
            .Replace("فعال سازی", "فعال")
            .Replace("غیر فعال", "غیرفعال")
            .Replace("پشتیبان گیری", "بکاپ")
            .Replace("بک اپ", "بکاپ")
            .Replace("پس زمینه", "پسزمینه")
            .Replace("به روز رسانی", "اپدیت")
            .Replace("کارت شبکه", "اداپتور")
            .Replace("دی ان اس", "dns")
            .Replace("پاکش کنم", "حذف")
            .Replace("از روی", " ")
            .Replace("چاپ گر", "چاپگر")
            .Replace("درایورام", "درایور")
            .Replace("درایورای", "درایور")
            .Replace("پاک کنم", "حذف")
            .Replace("به روزرسانی", "اپدیت")
            .Replace("ای پی", "ip")
            .Replace("سی پی یو", "cpu")
            .Replace("فضای خالی", "فضاخالی")
            .Replace("سیستم عامل", "ویندوز")
            .Replace("رمز عبور", "پسورد")
            .Replace("نام کاربری", "کاربر")
            .Replace("نرم افزار", "برنامه")
            .Replace("روشن بودن", "uptime")
            .Replace("مدیر وظایف", "taskmgr")
            .Replace("مک ادرس", "mac")
            .Replace("فشرده سازی", "فشرده");
    }
    IEnumerable<string> SearchTerms(string s)
    {
        foreach (string t in System.Text.RegularExpressions.Regex.Split(NormalizeQuery(s), @"[^\p{L}\p{Nd}]+"))
        {
            if (t.Length < 2)
                continue;
            string w = t, z;
            if (!synonyms.ContainsKey(w) && w[0] >= 1536)
            {
                foreach (string end in new[] { "هایمان", "هامون", "هارو", "هامو", "های", "هام", "هارا", "ها", "مو",
                                               "رو", "ام", "م", "و" })
                    if (w.Length > end.Length + 1 && w.EndsWith(end) &&
                        (end.StartsWith("ها") || synonyms.ContainsKey(w.Substring(0, w.Length - end.Length))))
                    {
                        w = w.Substring(0, w.Length - end.Length);
                        break;
                    }
            }
            if (synonyms.TryGetValue(w, out z))
                w = z;
            if (w != "_")
                yield return w;
        }
    }
    Dictionary<string, string> commandAliases = new Dictionary<string, string>();
    void BuildSearchIndex()
    {
        foreach (var pair in sql("select alias,target from catalog.aliases16"))
            commandAliases[pair[0]] = pair[1];
        foreach (
            var line in
            @"_ چطوری چطور چگونه چه میشه میخوام میخام میخواهم میتونم میشه میشه لطفا دستور راه برای یک یه همه تمام از به تو توی روی با رو را که این من کردن کنم کنم کن بکن بکنم کنم کردن کرد باشه هست است کجاست چی چیه کدوم کجا چجوری بهم تا هم ها های برام میده میاد دارم بگیرم بگیر گرفتن میدم بدم بده دادن سیستمم سیستممو کامپیوترم کامپیوترمو the how can my do to in on of for is me
حذف حذفش پاک برداشتن بردار پاکش uninstall remove delete erase clear اناینستال پاککردن del
نمایش دیدن مشاهده نشون نشان ببینم ببین لیست فهرست گرفتن دریافت get show view list display check ببینمش بدونم
ساخت ساختن بساز بسازم ایجاد درست new create make
افزودن اضافه add
نصب install
تغییر تنظیم set change عوض
شروع اجرا باز start run launch
توقف بستن ببند ببندش ببندم قطع stop kill end terminate
ریستارت ریست restart reboot
خاموش shutdown
فعال enable
غیرفعال disable
بکاپ پشتیبانیگیری backup پشتیبان export صدور
اپدیت بروزرسانی update upgrade
جستجو جستجوی پیدا یافتن سرچ find search locate
کپی copy کپیبرداری
انتقال جابجایی move
دانلود download
بررسی تست test verify
تعمیر ترمیم repair fix
اتصال ارتباط connect connection
درایور driver drivers راهانداز
چاپگر پرینتر printer printers
چاپ پرینت print
سرویس service services
پردازش فرایند پروسه process processes
برنامه app apps program programs application software
فایل file files
پوشه فولدر شاخه دایرکتوری folder directory directories folders
کاربر کاربری یوزر user users account حساب
پسورد رمز گذرواژه password
گروه group groups
شبکه network net
اداپتور adapter interface
وایفای وای wifi wireless wlan
اینترنت internet
دیسک هارد disk drive دیسکها درایو
پارتیشن partition
حافظه رم ram memory
پردازنده cpu processor
ویندوز windows win
سیستم کامپیوتر رایانه pc computer system
مدل مشخصات اطلاعات information info details
نام اسم name
زمان ساعت time
تاریخ date
مسیر path
مخفی hidden
رجیستری registry
ماژول module modules
رویداد event events
لاگ گزارش log logs
خطا ارور error errors
فشرده zip compress
فایروال firewall
راهنما help
تاریخچه history سابقه
دستورها فرمان command commands
بلوتوث bluetooth
فضاخالی free
صف queue
پورت port ports
uptime اپتایم
اسکریپت script
وظیفه تسک task
نسخه version ورژن
اشتراک share shared
امنیت security
گواهی certificate
ایپی ip ipv4
dns دیاناس
mac مک
بسته package
پرینترها چاپگرها".Split('\n'))
        {
            var a = line.Trim().Split(' ');
            foreach (string t in a)
                synonyms[t] = a[0];
        }
        synonyms["گرفتن"] = "_";
        synonyms["printers"] = "چاپگر";
        foreach (var a in data.Where(x => x[0] != "Mine"))
        {
            string n = a[1];
            var m = new Dictionary<string, int>();
            searchWeights[key(a)] = m;
            Action<string, int> put = (s, v) =>
            {
                foreach (string word in SearchTerms(s))
                    if (!m.ContainsKey(word) || m[word] < v)
                        m[word] = v;
            };
            put(System.Text.RegularExpressions.Regex.Replace(n, @"([a-z])([A-Z])", "$1 $2") + " " + a[3] + " " + a[4],
                10);
            put(a[2], 2);
            if (searchIndex.ContainsKey(n))
            {
                put(guides[n][7], 4);
                foreach (var c in byName[n])
                    put(c[2] + " " + c[3] + " " + c[1], 3);
            }
            foreach (var line in @"pnputil حذف نصب بکاپ درایور دستگاه driver
Get-PrintJob نمایش صف چاپگر
Get-Job نمایش کار پسزمینه
Get-History نمایش تاریخچه پاورشل
Get-IseSnippet نمایش قطعه کد
prnport نمایش پورت چاپگر
prnjobs نمایش صف چاپگر
Get-PSSession نمایش نشست پاورشل
Wait-Job انتظار کار پسزمینه
Get-PSSessionCapability نمایش مجوز نشست
Get-Help نمایش راهنما پاورشل
Remove-PrinterDriver حذف درایور چاپگر
Get-PrinterDriver نمایش درایور چاپگر
driverquery نمایش درایور
Get-Service نمایش سرویس
Stop-Service توقف سرویس
Restart-Service ریستارت سرویس
taskkill توقف برنامه پردازش
tasklist نمایش برنامه پردازش
ipconfig نمایش ip شبکه
getmac نمایش mac شبکه
mkdir ساخت پوشه
rmdir حذف پوشه
dir نمایش فایل پوشه مخفی
del حذف فایل
copy کپی فایل
move انتقال فایل
ren تغییر نام فایل پوشه
hostname نمایش نام سیستم
whoami نمایش نام کاربر
systeminfo نمایش مشخصات سیستم ویندوز رم پردازنده
shutdown خاموش ریستارت سیستم
Get-Uptime نمایش uptime
netsh وایفای شبکه
Get-NetAdapter نمایش اداپتور شبکه
Get-LocalUser نمایش کاربر
Get-Volume نمایش فضاخالی دیسک
cleanmgr موقت فضاخالی دیسک
wevtutil نمایش لاگ رویداد
winget نصب حذف اپدیت برنامه
sfc تعمیر فایل سیستم
Get-PrintJob نمایش صف چاپ
Get-History نمایش تاریخچه فرمان
Get-Help نمایش راهنما
Get-ChildItem نمایش فایل پوشه
Get-WinEvent نمایش لاگ رویداد
Get-Process نمایش پردازش
Compress-Archive فشرده فایل پوشه".Split('\n'))
            {
                var b = line.Trim().Split(' ');
                if (n == b[0])
                    put(string.Join(" ", b.Skip(1)), 14);
            }
        }
    }
    int RankResult(string[] a, string[] tokens, string q)
    {
        string n = norm(a[1]);
        if (n == q)
            return 10000;
        if (commandAliases.ContainsKey(q) && commandAliases[q] == a[1])
            return 9000;
        if (tokens.Length == 0)
            return 0;
        Dictionary<string, int> m;
        if (!searchWeights.TryGetValue(key(a), out m))
            return 0;
        int score = 0, hits = 0;
        foreach (string t in tokens)
        {
            int v;
            if (m.TryGetValue(t, out v))
            {
                score += v;
                hits++;
            }
        }
        if (hits == 0 || hits * 2 < tokens.Length || score < 4 && tokens.Length > 1)
            return 0;
        if (tokens.Length > 1 && hits == 1 &&
            " حذف نمایش ساخت تغییر شروع توقف نصب افزودن ".Contains(" " + tokens.First(t => m.ContainsKey(t)) + " "))
            return 0;
        if (hits < tokens.Length && tokens.Length == 2)
            return 0;
        return score + hits * 8 + (hits == tokens.Length ? 20 : 0);
    }

    bool serviceView(string q)
    {
        if (q.Contains("whatif") || q.Contains("-name") || q.Contains("&&") || q.Contains("restart-service"))
            return false;
        bool reset = new[] { "ریست",
                             "ریستارت",
                             "ریاستارت",
                             "رستارت",
                             "restart",
                             "reset",
                             "راهاندازیمجدد",
                             "شروع‌مجدد",
                             "دوبارهراهاندازی",
                             "خاموشروشن" }
                         .Any(v => q.Contains(norm(v)));
        bool svc = q.Contains("سرویس") || q.Contains("سرويس") || q.Contains("service");
        bool spool = q.Contains("spooler") || q.Contains("اسپولر") || q.Contains("اسپول");
        bool printer =
            spool || q.Contains("چاپ") || q.Contains("پرینتر") || q.Contains("printer") || q.Contains("print");
        bool generic = new[] { "ریستسرویس",          "ریستسرویسها",          "ریستارتسرویس",      "ریستارتسرویسها",
                               "راهاندازیمجددسرویس", "راهاندازیمجددسرویسها", "restartservice",    "restartservices",
                               "resetservice",       "ریستسرویسویندوز",      "ریستسرویسهایویندوز" }
                           .Contains(q);
        if (!generic && !(spool && (reset || q == "spooler" || q == "printspooler" || q == "اسپولر") ||
                          printer && svc && (reset || q == "سرویسپرینتر" || q == "سرویسچاپگر" || q == "سرویسچاپ")))
            return false;
        Action<string> cardByCode = c => tile(cards.First(x => x[1] == c));
        Action<string> link = n => btn(body, n, () => open(data.First(a => a[1] == n && a[0] != "Mine"))).Foreground =
            blue;
        if (generic)
        {
            pair(body, "Restart a Windows service", "راه‌اندازی مجدد سرویس ویندوز", true);
            pair(body, "1. Find the service Name. Use one exact name.",
                 "۱. از ستون Name نام دقیق یک سرویس را انتخاب کن.");
            cardByCode("Get-Service | Select-Object Name, DisplayName, Status");
            pair(body, "2. Preview first. Check dependencies before any restart.",
                 "۲. پیش‌نمایش را بررسی کن. قبل از ریست، وابستگی‌ها را " +
                 "ببین.");
            cardByCode("Restart-Service -Name \"LabService\" -WhatIf");
            pair(body, "3. After approval, omit WhatIf and use PassThru to check status.",
                 "۳. اگر توقف سرویس مجاز است، در پاورشل مدیر به جای ‎-WhatIf از ‎-PassThru استفاده کن. نتیجه " +
                 "باید Running باشد.");
            btn(body, L("Printer service", "ریست سرویس پرینتر"),
                () =>
                { search.Text = "ریست سرویس پرینتر"; },
                true);
            link("Restart-Service");
            return true;
        }
        pair(body, "Print Spooler", "سرویس چاپگر", true);
        pair(body, "1. Check status in CMD. Wait for pending states.",
             "۱. در CMD وضعیت را ببین. اگر در حال تغییر است، صبر کن.");
        cardByCode("sc query Spooler");
        pair(body, "2. RUNNING · Choose ONE restart method.", "۲. اگر RUNNING است، فقط یکی از دو روش را انتخاب کن.");
        cardByCode("Restart-Service -Name Spooler -PassThru");
        cardByCode("net stop spooler && net start spooler");
        pair(body, "STOPPED · Start only, as administrator.", "اگر STOPPED است، فقط این فرمان را در CMD مدیر وارد کن.");
        cardByCode("net start spooler");
        pair(body, "3. Recheck status. If RUNNING, print one test page.",
             "۳. وضعیت را دوباره بررسی کن. اگر RUNNING شد یک صفحه آزمایشی چاپ کن.");
        link("Printing");
        link("Restart-Service");
        return true;
    }
    string intent(string q)
    {
        string fa = "ضصثقفغعهخحجچشسیبلاتنمکگظطزرذدپو", en = "qwertyuiop[]asdfghjkl;'zxcvbnm,";
        string flip = new string(q.Select(c => fa.Contains(c) ? en[fa.IndexOf(c)] : c).ToArray());
        if (data.Any(a => a[1].ToLowerInvariant() == flip))
            return flip;

        if (q.Contains("اینترنت") && !q.Contains("درایور") || q == "offline")
            return "Internet";
        if (q.Contains("کندی") || q.Contains("سیستممکند"))
            return "Slow PC";
        if (q.Contains("مکادرس") || q.Contains("مکآدرس") || q.Contains("macaddress"))
            return "getmac";
        if (q.Contains("عمومی") || q.Contains("publicip"))
            return q;
        if (q.Contains("ایپی") || q.Contains("myip") || q == "ip" || q.Contains("ipسیستم") || q.Contains("ipمن") ||
            q.Contains("ipادرس"))
            return q.Contains("کامل") || q.Contains("جزئیات") ? "ipconfig/all" : "ipconfig";
        if (q.Contains("مرتبکردن") || q.Contains("مرتبسازی") || q.Contains("تکراری") && !q.Contains("حذف"))
            return "sort-object";
        if (q.Contains("فرسودگی") || q.Contains("دمایدیسک"))
            return "get-storagereliabilitycounter";
        if (q.Contains("بوتامن"))
            return "confirm-securebootuefi";
        if (q.Contains("مخفی") && !q.Contains("حذف") && !q.Contains("پاک"))
            return "dir/a";
        if (q.Contains("پوشهقبلی") || q.Contains("پوشهبرگرد"))
            return "cd..";
        if (q.Contains("برنامههایباز"))
            return "tasklist";
        if (q.Contains("مشخصاتسیستم") || q.Contains("مشخصاتکامپیوتر"))
            return "systeminfo";
        if (q.Contains("dns") && q.Contains("پاک"))
            return "ipconfig/flushdns";
        if (q.Contains("اسمکامپیوتر"))
            return "hostname";
        if (q.Contains("نسخهویندوز"))
            return "ver";
        if (q.Contains("timedout"))
            return "tracert";
        if (q.Contains("unreachable"))
            return "ipconfig";
        if (q.Contains("couldnotfindhost"))
            return "nslookup";
        if (q.Contains("accessisdenied"))
            return "whoami";
        if (q.Contains("پیدانمیکند") || q.Contains("cannotfindthepath"))
            return "dir";
        if (q == "pign" || q == "pnig")
            return "ping";
        return q;
    }
    string detect(string node, string text)
    {
        var hits = new HashSet<string>();
        foreach (string line in text.ToLowerInvariant().Split('\n'))
        {
            string s = line.Trim();
            if (node == "print" || node == "wait")
            {
                var m = System.Text.RegularExpressions.Regex.Match(
                    s, @"^(stopped|running|startpending|stoppending)\s+spooler(?:\s|$)");
                if (m.Success)
                    hits.Add(m.Groups[1].Value.StartsWith("stoppe") ? "start"
                             : m.Groups[1].Value == "running"       ? "queue"
                                                                    : "wait");
            }
            if (node == "start" && s == "the print spooler service was started successfully.")
                hits.Add("test");
            if ((node == "start" || node == "print") && s.Contains("timely fashion"))
                hits.Add("wait");
            if ((node == "start" || node == "print") && s.Contains("access is denied"))
                hits.Add("deny");
            if (node == "router")
            {
                if (s.Contains("unreachable"))
                    hits.Add("link");
                if (s.Contains("timed out"))
                    hits.Add("trace");
                if (s.StartsWith("reply from") && s.Contains("ttl=") || s.Contains("could not find host"))
                    hits.Add("dns");
            }
            if (node == "net")
            {
                if (s.Contains("media disconnected") || s.Contains("ipv4") && s.Contains("169.254."))
                    hits.Add("link");
                if (s.Contains("default gateway") && s.Contains(".") && char.IsDigit(s.Last()))
                    hits.Add("router");
            }
            if (node == "verify")
            {
                if (s.Contains("did not find any integrity violations"))
                    hits.Add("ok");
                if (s.Contains("found integrity violations"))
                    hits.Add("fix");
            }
        }
        if (node == "wait" && text.ToLowerInvariant().Contains("service_name: spooler") &&
            text.ToLowerInvariant().Split(new[] { "service_name:" }, StringSplitOptions.None).Length == 2)
        {
            if (text.Contains("STOPPED"))
                hits.Add("start");
            if (text.Contains("RUNNING"))
                hits.Add("queue");
        }
        return hits.Count == 1 ? hits.First() : "";
    }
    void flow(Panel parent, string root)
    {
        var past = new Stack<string>();
        var panel = stack(parent);
        Action<string> render = null;
        render = node =>
        {
            panel.Children.Clear();
            var a = steps.First(x => x[0] == node);
            var bar = stack(panel, true);
            if (past.Count > 0)
            {
                btn(bar, L("← Back", "بازگشت"), () => render(past.Pop()));
                btn(bar, L("Restart", "از اول"),
                    () =>
                    {
                        past.Clear();
                        render(root);
                    });
            }
            txt(bar, a[1], 16, true).Foreground = blue;

            pair(panel, a[3], a[4], true);
            if (a[2] != "")
            {
                var row15 = new WrapPanel();
                panel.Children.Add(row15);
                if (a[1].Contains("CMD"))
                    chip(row15, "CMD", 0, "Command Prompt");
                if (a[1].Contains("PowerShell"))
                    chip(row15, "PS", 1, "PowerShell");
                if (a[1].Contains("Admin"))
                    chip(row15, "Admin", 2, "Administrator");
                code(panel, () => a[2]);
            }
            if (a[5] == "")
                return;
            Action<string> go = next =>
            {
                past.Push(node);
                render(next);
            };
            pair(panel, "What happened?", "نتیجه چی بود؟");
            var w = new WrapPanel();
            panel.Children.Add(w);
            foreach (string part in a[5].Split(';'))
            {
                var x = part.Split('~');
                btn(w, x[0], () => go(x[1])).Background = soft;
            }
            if (!" print start wait net router verify ".Contains(" " + node + " "))
                return;
            var exp = new Expander { IsExpanded = node == "print" && root == "print",
                                     Header = L("Smart Paste   ·   Paste output locally", "تحلیل آفلاین خروجی دستور"),
                                     Foreground = blue, Margin = new Thickness(6, 14, 6, 5), FontSize = 16 };
            panel.Children.Add(exp);
            var p = stack(null);
            exp.Content = p;
            pair(p, "English Windows output only. Paste one result.",
                 "یک نتیجه با قالب انگلیسی ویندوز وارد کن. متن ذخیره " +
                 "نمی‌شود.");
            var box = edit(p, "", true);
            box.Height = 72;
            box.MaxLength = 16000;
            box.IsUndoEnabled = false;
            var res = stack(null);
            btn(p, L("Analyze", "بررسی"),
                () =>
                {
                    res.Children.Clear();
                    string hit = detect(node, box.Text);
                    box.Clear();
                    if (hit == "" || hit == node)
                    {
                        pair(res, "Unclear. Select the result above.",
                             "نتیجه واضح نیست. از گزینه‌های بالا انتخاب کن.");
                        return;
                    }
                    var step = steps.First(x => x[0] == hit);
                    txt(res, L("Suggested next step", "مرحله پیشنهادی"), 15, true).Foreground = blue;
                    pair(res, step[3], step[4]);
                    btn(res, L("Next step", "مرحله بعد"), () => go(hit), true);
                    res.Dispatcher.BeginInvoke(new Action(() => res.BringIntoView()));
                },
                true);
            p.Children.Add(res);
            box.TextChanged += (o, e) => res.Children.Clear();
        };
        render(root);
    }

    void reference(string[] a)
    {
        var raw = a[7];
        bool ps = a[0] == "PowerShell";
        var ex = new Expander {
            Header = L(ps ? "Syntax  ·  Show all forms" : "Full reference  ·  English", "نمایش راهنمای کامل انگلیسی"),
            Foreground = blue, FontSize = 16, FontWeight = FontWeights.SemiBold, Margin = new Thickness(6, 12, 6, 10)
        };
        body.Children.Add(ex);
        ex.Expanded += (o, e) =>
        {
            if (ex.Content != null)
                return;
            var p = stack(null);
            ex.Content = p;
            var blocks = System.Text.RegularExpressions.Regex.Split(raw.Trim(), @"\n\s*\n");
            int num = 0;
            foreach (string s in blocks)
            {
                if (string.IsNullOrWhiteSpace(s))
                    continue;
                if (ps)
                    txt(p, L("Form ", "حالت ") + (++num), 14, true).Foreground = blue;
                var t = edit(p, s.Trim(), true);
                t.Height = double.NaN;
                t.IsReadOnly = true;
                t.FontFamily = new FontFamily("Consolas");
                t.FontWeight = FontWeights.Normal;
                t.FontSize = 15;
                t.Margin = new Thickness(2, 5, 2, 5);
                TextBlock.SetLineHeight(t, 24);
            }
        };
    }

    void detail(string[] a)
    {
        var n = a[1];
        var h = stack(body, true);
        btn(h, "←   " + label(a[0]) + "   /   " + a[2], back).Foreground = blue;
        var title = stack(body, true);
        var name = txt(title, n, 29, true);
        name.MaxWidth = Math.Max(390, ActualWidth - 420);
        bool fav = stars.Contains(key(a));
        var star =
            btn(title, fav ? "★" : "☆",
                () =>
                {
                    sql(fav ? "delete from fav where k=" + Q(key(a)) : "insert into fav values(" + Q(key(a)) + ")");
                    load();
                    show();
                });
        star.FontSize = 25;
        star.Foreground = paint("#EBA500");
        bool build = a[0] == "CMD" && new[] { "ping", "ipconfig", "tracert", "tasklist", "dir" }.Contains(n) ||
                     a[0] == "PowerShell" && new[] { "Get-Process", "Get-Service", "Test-Connection" }.Contains(n);
        if (build)
        {
            var line = stack(body, true);
            btn(line, L("Simple", "ساده"),
                () =>
                {
                    gui = false;
                    show();
                },
                !gui);
            btn(line, L("GUI Mode", "حالت گرافیکی"),
                () =>
                {
                    gui = true;
                    show();
                },
                gui);
        }
        var desc = new Grid { Background = soft, Margin = new Thickness(4, 10, 4, 3) };
        body.Children.Add(desc);
        desc.ColumnDefinitions.Add(new ColumnDefinition());
        if (lang == 0)
            desc.ColumnDefinitions.Add(new ColumnDefinition());
        if (lang != 1)
            txt(desc, a[4]).Padding = new Thickness(8);
        if (lang != 2)
        {
            var f = txt(desc, a[3]);
            Grid.SetColumn(f, lang == 0 ? 1 : 0);
            f.FlowDirection = FlowDirection.RightToLeft;
            f.Padding = new Thickness(8);
        }
        if (a[0] == "Mine")
            btn(body, L("Edit", "ویرایش"), () => form(a));
        var own = (a[0] == "CMD" || a[0] == "PowerShell") && byName.ContainsKey(n) ? byName[n] : new List<string[]>();
        if (own.Count > 0)
        {
            var access = guides[n][2];
            var bar = stack(body, true);
            txt(bar,
                access == "Admin"     ? L("Administrator", "دسترسی مدیر")
                : access == "Depends" ? L("Access depends on target and options",
                                          "دسترسی وابسته به مقصد و گزینه‌ها")
                                      : L("Standard usage", "کاربرد معمولی"),
                14, true)
                .Foreground = blue;
            txt(bar, "·  " + own.Count + "  " + L("cards", "کارت"), 14);
        }
        if (a[0] == "Fix")
        {
            flow(body, n == "Internet" ? "net" : n == "Slow PC" ? "slow" : n == "Windows repair" ? "repair" : "print");
            {
                var prev = body;
                var exp =
                    new Expander { Header = L("All steps", "همه مراحل"), Foreground = blue, Margin = new Thickness(6) };
                prev.Children.Add(exp);
                body = stack(null);
                exp.Content = body;
                guide(n);
                body = prev;
            }
        }
        if (gui && build)
            builder(n);
        else if (own.Count > 0)
        {
            foreach (var x in own.Take(focus ? (n == "cd" ? 4 : 3) : 100))
                tile(x);
            if (focus && own.Count > (n == "cd" ? 4 : 3))
            {
                var ex =
                    new Expander { Header = L("More examples", "مثال‌های بیشتر"), Foreground = blue };
                body.Children.Add(ex);
                var old = body;
                body = stack(null);
                ex.Content = body;
                foreach (var x in own.Skip(n == "cd" ? 4 : 3))
                    tile(x);
                body = old;
            }
            if (" ping ipconfig sc sfc ".Contains(" " + n + " "))
            {
                var ex = new Expander { Header = L("What happened?", "نتیجه چی بود؟"), Foreground = blue,
                                        Margin = new Thickness(6), FontSize = 17 };
                body.Children.Add(ex);
                var p = stack(null);
                ex.Content = p;
                flow(p, n == "ping" ? "router" : n == "ipconfig" ? "net" : n == "sc" ? "print" : "verify");
            }
        }
        else if (a[0] != "Fix")
        {
            bool refpage = a[0] == "CMD" || a[0] == "PowerShell";
            {
                code(body, () => a[5] == "" ? n : a[5]);
                if (refpage && a[5] == "")
                {
                    var tokens =
                        System.Text.RegularExpressions.Regex
                            .Matches(a[7], a[0] == "PowerShell" ? @"(?<![\w])-([A-Za-z]\w+)" : @"(?<!\w)[/-][a-zA-Z]+")
                            .Cast<System.Text.RegularExpressions.Match>()
                            .Select(m => m.Value)
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .Take(6)
                            .ToList();
                    if (tokens.Count > 0)
                    {
                        pair(body, "Options at a glance", "چند گزینه در یک نگاه", true);
                        var wp = new WrapPanel();
                        body.Children.Add(wp);
                        foreach (var opt in tokens)
                        {
                            var chip = txt(wp, opt, 15, true);
                            chip.Background = soft;
                            chip.Foreground = blue;
                            chip.Padding = new Thickness(9, 5, 9, 5);
                        }
                    }
                    pair(body, "Name only. Check required arguments before use.",
                         "فقط نام دستور کپی می‌شود. پارامترهای لازم را بررسی " +
                         "کنید.");
                }
            }
        }

        if (own.Count > 0)
            ShowGuide(a);
        var orig = body;
        if (focus && a[0] != "Fix" && (a[6] != "" || a[8] != ""))
        {
            var expand = new Expander { Header = L("Tips and related commands", "نکات و دستورات مرتبط"),
                                        Foreground = blue, Margin = new Thickness(6), FontSize = 16 };
            body.Children.Add(expand);
            body = stack(null);
            expand.Content = body;
        }
        if (a[0] != "Fix" && a[6] != "")
        {
            txt(body, L("Parameters & notes", "پارامترها و نکات"), 19, true);
            foreach (var line in a[6].Split('\n'))
            {
                var parts = line.Split('•');
                if (parts.Length == 2)
                {
                    var g = new Grid { Background = soft, Margin = new Thickness(3, 1, 3, 1) };
                    body.Children.Add(g);
                    g.ColumnDefinitions.Add(new ColumnDefinition());
                    g.ColumnDefinitions.Add(new ColumnDefinition());
                    txt(g, parts[0], 15);
                    var f = txt(g, parts[1].Trim(), 15);
                    f.FlowDirection = FlowDirection.RightToLeft;
                    Grid.SetColumn(f, 1);
                }
                else
                    txt(body, line, 15);
            }
        }
        var rel = a[8].Split(',')
                      .Select(s => data.FirstOrDefault(x => x[1] == s && x[0] != "Mine"))
                      .Where(x => x != null)
                      .ToList();
        if (rel.Count > 0)
        {
            pair(body, "Related commands", "دستورات مرتبط", true);
            row(null, 0, L("Command", "دستور"));
            int idx = 0;
            foreach (var x in rel)
            {
                var r = (string[])x.Clone();
                if (a[0] == "PowerShell" && x[0] == "PowerShell")
                {
                    bool same = n.Split('-').Last() == x[1].Split('-').Last();
                    r[3] = (same ? "همان موضوع، " : "ابزار مرتبط، ") + x[3];
                    r[4] = (same ? "Same object · " : "Related tool · ") + x[4];
                }
                rowRelated(r, x, idx++);
            }
        }
        body = orig;
        if (a[7] != "")
            reference(a);

    }
    void builder(string n)
    {
        bool host = n == "ping" || n == "tracert" || n == "Test-Connection";
        var arg = edit(body, host                 ? "localhost"
                             : n == "Get-Process" ? "explorer"
                             : n == "Get-Service" ? "Spooler"
                                                  : "");
        arg.Visibility = host || n.StartsWith("Get") ? Visibility.Visible : Visibility.Collapsed;
        var opts = new ComboBox { FontSize = 16, Padding = new Thickness(7), Margin = new Thickness(4),
                                  ItemsSource = (n == "ping"              ? "-n 4|-t|-4|-6|-n 10"
                                                 : n == "tracert"         ? "-d|-4|-6"
                                                 : n == "ipconfig"        ? "/all|/displaydns"
                                                 : n == "tasklist"        ? "/fo table|/fo csv|/v"
                                                 : n == "dir"             ? "/a|/b|/o:n"
                                                 : n == "Test-Connection" ? "-Count 2|-Count 4"
                                                                          : "-Name")
                                                    .Split('|'),
                                  SelectedIndex = 0 };
        body.Children.Add(opts);
        var result = stack(body);
        Action update = () =>
        {
            result.Children.Clear();
            if (arg.Visibility == Visibility.Visible &&
                (!System.Text.RegularExpressions.Regex.IsMatch(arg.Text, @"^[a-zA-Z0-9_][a-zA-Z0-9_.:-]*$")))
            {
                txt(result, L("Enter a name or address", "نام یا آدرس معتبر وارد کنید"));
                return;
            }
            code(result,
                 () => n + " " + opts.SelectedItem + (arg.Visibility == Visibility.Visible ? " " + arg.Text : ""));
        };
        arg.TextChanged += (o, e) => update();
        opts.SelectionChanged += (o, e) => update();
        update();
    }
    void form(string[] a)
    {
        body.Children.Clear();
        txt(body, label("Mine"), 24, true);
        txt(body, L("Name", "نام"));
        var name = edit(body, a == null ? "" : a[1]);
        name.IsReadOnly = a != null;
        txt(body, L("Description", "توضیحات"));
        var info = edit(body, a == null ? "" : a[3]);
        txt(body, L("Command", "دستور"));
        var cmd = edit(body, a == null ? "" : a[5], true);
        var h = stack(body, true);
        btn(h, L("Save", "ذخیره"),
            () =>
            {
                string n = name.Text.Trim();
                if (n.Length == 0 || cmd.Text.Trim() == "" || n.Length > 64 ||
                    a == null && data.Any(x => x[0] == "Mine" && x[1] == n))
                {
                    MessageBox.Show(L("Provide a unique name (1–64) and a command.",
                                      "نام غیرتکراری تا ۶۴ حرف و دستور را وارد کنید"));
                    return;
                }
                sql("insert or replace into mine values('Mine'," + Q(n) + ",'Personal • شخصی'," + Q(info.Text) + "," +
                    Q(info.Text) + "," + Q(cmd.Text) + ",'','','')");
                load();
                nav("Mine");
            },
            true);
        btn(h, L("Cancel", "لغو"), show);
        if (a != null)
            btn(h, L("Delete", "حذف"),
                () =>
                {
                    if (MessageBox.Show(a[1] + " ?", L("Delete", "حذف"), MessageBoxButton.YesNo) ==
                        MessageBoxResult.Yes)
                    {
                        sql("delete from mine where name=" + Q(a[1]));
                        sql("delete from fav where k=" + Q(key(a)));
                        load();
                        nav("Mine");
                    }
                });
    }
    internal Atlas()
    {
        Title = "CommandAtlas 1.7.2";
        FontFamily = new FontFamily("Segoe UI");
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Width = Math.Min(1180, SystemParameters.WorkArea.Width);
        Height = Math.Min(805, SystemParameters.WorkArea.Height);
        MinWidth = 860;
        MinHeight = 590;
        Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
            System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location)
                .Handle,
            Int32Rect.Empty, System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
        Resources.Add(
            typeof(B),
            XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                             @"TargetType='Button'><Setter Property='Template'><Setter.Value><ControlTemplate " +
                             @"TargetType='Button'><Border Background='{TemplateBinding Background}' " +
                             @"CornerRadius='8' Padding='{TemplateBinding Padding}'><Grid><Border Name='hover' " +
                             @"Margin='-9,-7' CornerRadius='6'/><ContentPresenter " +
                             @"HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}' " +
                             @"VerticalAlignment='Center'/></Grid></Border><ControlTemplate.Triggers><Trigger " +
                             @"Property='IsMouseOver' Value='True'><Setter TargetName='hover' Property='Background' " +
                             @"Value='#302F89FA'/></Trigger></ControlTemplate.Triggers></ControlTemplate></" +
                             @"Setter.Value></Setter></Style>"));
        Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
        if (!File.Exists("Commands.db") || sqlite3_open16("UserData.db", out db) != 0)
            throw new Exception("Extract all files into a writable folder.");
        sql("PRAGMA encoding = 'UTF-8'");
        sql("attach database 'Commands.db' as catalog");
        sql("create table if not exists mine(kind,name primary key,cat,fa,en,code,info,raw,links)");
        sql("create table if not exists fav(k primary key)");
        sql("create table if not exists prefs(id primary key,lang,dark)");
        sql("create table if not exists notes(k primary key,v)");
        sql("create table if not exists recent(k unique)");
        sql("create table if not exists options(id primary key,f,t,s)");
        foreach (var x in sql("select f,t,s from options"))
        {
            focus = x[0] == "1";
            track = x[1] == "1";
            smart = x[2] == "1";
        }
        if (sql("select name from catalog.sqlite_master where name in " +
                "('cards','steps','guide14','lessons15','coverage17')")
                .Count != 5)
            throw new Exception("Use the Commands.db included with CommandAtlas 1.7.2");
        LoadCatalog();
        if (!cards.Any(x => x[4] == "service171"))
            throw new Exception("Use Commands.db from 1.7.2");
        steps = sql("select * from catalog.steps");
        foreach (var a in sql("select lang,dark from prefs"))
        {
            lang = int.Parse(a[0]);
            dark = a[1] == "1";
        }
        load();
        BuildSearchIndex();
        shell();
        PreviewKeyDown += (o, e) =>
        {
            if (e.Key == Key.K && Keyboard.Modifiers == ModifierKeys.Control)
            {
                search.Focus();
                search.SelectAll();
                e.Handled = true;
            }
            if (e.Key == Key.Escape)
            {
                if (current != null)
                    back();
                else
                    nav("Home");
            }
            if (e.Key == Key.Enter && search.IsKeyboardFocused)
            {
                var a = data.FirstOrDefault(x => norm(x[1]) == norm(query));
                if (a != null)
                    open(a);
            }
        };
    }
    [STAThread]
    static int Main()
    {
        try
        {
            var app = new Application();
            return app.Run(new Atlas());
        }
        catch (Exception)
        {
            MessageBox.Show("Could not start CommandAtlas. Extract all release files together into a writable folder.",
                            "CommandAtlas");
            return 1;
        }
    }
}
