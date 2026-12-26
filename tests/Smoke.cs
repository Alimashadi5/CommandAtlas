// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Atlas
{
    internal void Snapshot(string name)
    {
        UpdateLayout();
        var bitmap = new RenderTargetBitmap((int)ActualWidth, (int)ActualHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render((Visual)Content);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var file = File.Create(name + ".png")) encoder.Save(file);
    }
    internal void Check()
    {
        foreach (var entry in data.Where(a => a[0] == "CMD" || a[0] == "PowerShell"))
        {
            if (!byName.ContainsKey(entry[1]) || !guides.ContainsKey(entry[1]))
                throw new Exception(entry[1]);
            current = null;
            open(entry);
        }
        foreach (var row in steps)
            foreach (var option in row[5].Split(';'))
                if (option != "" && !steps.Any(t => t[0] == option.Split('~')[1]))
                    throw new Exception(row[0]);
        foreach (var name in kinds)
            nav(name);
        nav("Home");
        lang = 0;
        dark = false;
        smart = true;
        focus = true;
        shell();
        nav("Home");
        Snapshot("home");
        foreach (var text in new[] { "ریست سرویس پرینتر", "restart print spooler", "ریست سرویس ها" })
            if (!serviceView(norm(text)))
                throw new Exception(text);
        nav("Home");
        search.Text = "ریست سرویس پرینتر";
        Snapshot("printing");
        nav("Home");
        search.Text = "پاک کردن درایور";
        Snapshot("search");
        nav("Home");
        open(data.First(x => x[1] == "cd"));
        Snapshot("example");
        nav("Home");
        dark = true;
        lang = 1;
        shell();
        nav("Home");
        open(data.First(x => x[1] == "Get-Service"));
        Snapshot("dark");
        sql("begin");
        sql("insert or replace into notes values('sample','نمونه')");
        if (sql("select v from notes where k='sample'") [0][0] != "نمونه")
            throw new Exception("Unicode storage");
        sql("rollback");
    }
}
class Smoke
{
    [STAThread]
    static int Main()
    {
        try
        {
            var app = new Application();
            var view = new Atlas();
            view.Show();
            view.Check();
            view.Close();
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            return 1;
        }
    }
}
