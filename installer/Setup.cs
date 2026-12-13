// Iskele kurulum programı.
// Windows'un yerleşik .NET Framework derleyicisi (csc.exe, C# 5) ile derlenir; bu yüzden
// string interpolation, ?. ve benzeri yeni dil özellikleri bilerek kullanılmaz.
//
// Kullanım:
//   IskeleSetup.exe                      Kurulum penceresi
//   IskeleSetup.exe --silent             Sessiz kurulum (onay penceresi yok)
//   IskeleSetup.exe --uninstall          Kaldırma (Windows Ayarlar > Uygulamalar buradan çağırır)
//   IskeleSetup.exe --uninstall --confirmed   Iskele Ayarlar'ından çağrılır; ilk onayı atlar
//   IskeleSetup.exe --extract-test <dir> Arşivi yalnızca verilen klasöre açar (test)
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

static class Setup
{
    const string Version = "1.2.6";
    const string ProductName = "Iskele-CN";
    const string ProcessName = "IskeleCN";
    const string AppExe = ProcessName + ".exe";
    const string SetupExe = "IskeleCNSetup.exe";
    const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + ProductName;
    const string TemporaryUninstallerPrefix = "IskeleCN-uninstall-";


    static string Root { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", ProductName); } }
    static string DataDir { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ProductName); } }
    static string StartMenuLink { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), ProductName + ".lnk"); } }
    static string DesktopLink { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), ProductName + ".lnk"); } }

    // Installer language is selectable; remember it for uninstall.
    static string Language = "zh-CN";
    static string NormalizeLanguage(string value) { return value == "en" || value == "tr" ? value : "zh-CN"; }
    static readonly System.Collections.Generic.Dictionary<string, string> Translations = new System.Collections.Generic.Dictionary<string, string>
    {
        { "Iskele · Kurulum", "Iskele · Setup" },
        { "Iskele Kurulum", "Iskele Setup" },
        { "Masaüstünüz, sizin düzeniniz.", "Your desktop, your way." },
        { "Windows 10 / 11  ·  Sürüm ", "Windows 10 / 11  ·  Version " },
        { "Iskele dock önizlemesi", "Iskele dock preview" },
        { "Iskele'yi kurun", "Install Iskele" },
        { "Windows görev çubuğunun yerine geçen, widget'lı dock.", "A widget dock that replaces the Windows taskbar." },
        { "Yalnızca bu kullanıcı için kurulur. Yönetici izni gerekmez.", "Installs for this user only. No administrator permission required." },
        { "Gerekli .NET bileşenleri pakete dahildir.", "Required .NET components are included." },
        { "Kurulum konumu", "Installation folder" },
        { "Kurulumdan sonra Iskele'yi başlat", "Launch Iskele after installation" },
        { "Açık kaynak · GPL-3.0", "Open source · GPL-3.0" },
        { "Kur / Güncelle", "Install / Update" },
        { "Iskele başlatılamadı. Başlat menüsünden tekrar deneyebilirsiniz.", "Could not launch Iskele. You can try again from the Start menu." },
        { "Kuruluyor…", "Installing…" },
        { "Iskele kuruluyor", "Installing Iskele" },
        { "Dosyalar hazırlanıyor. Lütfen pencereyi açık tutun.", "Preparing files. Please keep this window open." },
        { "Iskele kullanıma hazır", "Iskele is ready" },
        { "Kurulum tamamlandı. Iskele'yi Başlat menüsünde bulabilirsiniz.", "Installation complete. You can find Iskele in the Start menu." },
        { "Kaldırmak için: Iskele Ayarlar > Genel veya Windows Ayarlar > Uygulamalar.", "Uninstall from Iskele Settings > General or Windows Settings > Apps." },
        { "Kurulum başarıyla tamamlandı.", "Installation completed successfully." },
        { "Tamamla", "Finish" },
        { "Bir gereksinim eksik", "A requirement is missing" },
        { ".NET 9 Desktop Runtime (x64) kurulmalı.", ".NET 9 Desktop Runtime (x64) must be installed." },
        { "Runtime’ı kurduktan sonra Kur / Güncelle düğmesine yeniden basın.", "After installing the runtime, click Install / Update again." },
        { ".NET 9 Desktop Runtime bulunamadı. İndirme sayfası açılsın mı?", ".NET 9 Desktop Runtime was not found. Open the download page?" },
        { "Kurulum tamamlanamadı", "Installation could not be completed" },
        { "Kurulum zaten çalışıyor.", "Another setup operation is already running." },
        { "Sorunu giderdikten sonra yeniden deneyebilirsiniz.", "Resolve the problem, then try again." },
        { "Yeniden dene", "Try again" },
        { "Iskele şu anda açık. Önce dock'a sağ tıklayıp Çıkış yapın, sonra kurulumu tekrar deneyin.", "Iskele is running. Right-click the dock and choose Exit, then retry setup." },
        { "Iskele bu bilgisayardan kaldırılsın mı?", "Uninstall Iskele from this computer?" },
        { "Geçersiz kaldırma çağrısı.", "Invalid uninstall command." },
        { "Iskele hâlâ açık. Dock'a sağ tıklayıp Çıkış yapın, sonra kaldırmayı tekrar deneyin.", "Iskele is still running. Right-click the dock and choose Exit, then retry uninstalling." },
        { "Beklenmeyen kurulum klasörü; hiçbir şey silinmedi.", "Unexpected installation folder; nothing was deleted." },
        { "Iskele kaldırıldı.", "Iskele was uninstalled." },
        { "Kişisel ayarlarınız, notlarınız ve ekran süresi verileriniz de silinsin mi?", "Delete your personal settings, notes and screen time data as well?" },
        { "Hayır derseniz ileride yeniden kurduğunuzda kaldığınız yerden devam edersiniz.", "Choose No to keep your data for a future installation." },
        { " Kişisel veriler de silindi.", " Personal data was also deleted." },
        { " Kişisel veriler silinemedi: ", " Could not delete personal data: " },
        { " Kişisel ayarlar korundu.", " Personal settings were kept." },
        { "Geçersiz arşiv yolu.", "Invalid archive path." }
    };
    static readonly System.Collections.Generic.Dictionary<string, string> Chinese = new System.Collections.Generic.Dictionary<string, string>
    {
        { "Iskele · Setup", "安装 Iskele-CN" },
        { "Iskele Setup", "Iskele-CN 安装程序" },
        { "Your desktop, your way.", "简体中文 Windows Dock" },
        { "Windows 10 / 11  ·  Version ", "Windows 10 / 11  ·  版本 " },
        { "Iskele dock preview", "Iskele-CN Dock 预览" },
        { "Install Iskele", "安装 Iskele-CN" },
        { "A widget dock that replaces the Windows taskbar.", "在桌面上固定应用、切换窗口和使用小组件。" },
        { "Installs for this user only. No administrator permission required.", "仅为当前用户安装，无需管理员权限。" },
        { "Required .NET components are included.", "安装包已包含所需的 .NET 组件。" },
        { "Installation folder", "安装位置" },
        { "Launch Iskele after installation", "完成后启动 Iskele-CN" },
        { "Open source · GPL-3.0", "开源 · GPL-3.0" },
        { "Install / Update", "安装 / 更新" },
        { "Could not launch Iskele. You can try again from the Start menu.", "无法启动 Iskele-CN。可从开始菜单重试。" },
        { "Installing…", "正在安装…" },
        { "Installing Iskele", "正在安装 Iskele-CN" },
        { "Preparing files. Please keep this window open.", "正在准备文件，请保持此窗口开启。" },
        { "Iskele is ready", "Iskele-CN 已就绪" },
        { "Installation complete. You can find Iskele in the Start menu.", "安装完成。可从开始菜单打开 Iskele-CN。" },
        { "Uninstall from Iskele Settings > General or Windows Settings > Apps.", "可在 Iskele-CN「设置 > 常规」或 Windows「设置 > 应用」中卸载。" },
        { "Installation completed successfully.", "安装成功。" },
        { "Finish", "完成" },
        { "Installation could not be completed", "安装未完成" },
        { "Another setup operation is already running.", "另一个安装或卸载操作正在运行。" },
        { "Resolve the problem, then try again.", "处理错误后重试。" },
        { "Try again", "重试" },
        { "Iskele is running. Right-click the dock and choose Exit, then retry setup.", "Iskele-CN 正在运行。请右键点击 Dock 并选择「退出」，然后重试安装。" },
        { "Uninstall Iskele from this computer?", "要从这台电脑卸载 Iskele-CN 吗？" },
        { "Invalid uninstall command.", "无效的卸载命令。" },
        { "Iskele is still running. Right-click the dock and choose Exit, then retry uninstalling.", "Iskele-CN 仍在运行。请右键点击 Dock 并选择「退出」，然后重试卸载。" },
        { "Unexpected installation folder; nothing was deleted.", "安装位置校验失败，未删除文件。" },
        { "Iskele was uninstalled.", "Iskele-CN 已卸载。" },
        { "Delete your personal settings, notes and screen time data as well?", "同时删除设置、便签和屏幕使用数据吗？" },
        { "Choose No to keep your data for a future installation.", "选择「否」可以在以后重新安装时继续使用这些数据。" },
        { " Personal data was also deleted.", " 已清理个人数据。" },
        { " Could not delete personal data: ", " 无法清理个人数据：" },
        { " Personal settings were kept.", " 已保留个人数据。" },
        { "Invalid archive path.", "无效的安装包路径。" }
    };
    static string Translate(string text, string language)
    {
        string english, chinese;
        if (!Translations.TryGetValue(text, out english)) return text;
        if (language == "tr") return text.Replace("Iskele", ProductName);
        if (language == "zh-CN" && Chinese.TryGetValue(english, out chinese)) return chinese;
        return english.Replace("Iskele", ProductName);
    }
    static string T(string text) { return Translate(text, Language); }
    static string Retranslate(string displayed, string previous)
    {
        foreach (var pair in Translations) if (displayed == Translate(pair.Key, previous)) return T(pair.Key);
        return displayed;
    }
    static void TranslateControls(Control parent, string previous)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is ComboBox) continue; // Keep language selection independent of translated copy.
            c.Text = Retranslate(c.Text, previous);
            if (c.AccessibleName != null) c.AccessibleName = Retranslate(c.AccessibleName, previous);
            TranslateControls(c, previous);
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        try { string saved = Path.Combine(Root, ".iskele-language"); if (File.Exists(saved)) Language = NormalizeLanguage(File.ReadAllText(saved).Trim()); } catch { }
        foreach (var arg in args) if (arg.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase)) Language = NormalizeLanguage(arg.Substring(7));
        bool silent = Has(args, "--silent") || Has(args, "/S");
        try
        {
            if (args.Length == 2 && args[0] == "--extract-test") { Extract(Path.GetFullPath(args[1])); return 0; }
            Application.EnableVisualStyles();

            if (Has(args, "--uninstall")) return StartUninstall(Has(args, "--confirmed"));
            if (args.Length >= 2 && args[0] == "--remove")
            {
                if (!IsTemporaryUninstaller()) throw new Exception(T("Geçersiz kaldırma çağrısı."));
                try { WithSetupLock(delegate { Remove(args[1]); }); return 0; }
                finally { ScheduleSelfDelete(); }
            }
            if (silent) { Install(); return 0; }

            ShowInstaller();
            return 0;
        }
        catch (Exception ex)
        {
            if (args.Length > 0 && args[0] == "--extract-test") { Console.Error.WriteLine(ex); return 1; }
            if (!silent) MessageBox.Show(ex.Message, T("Iskele Kurulum"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    static bool Has(string[] args, string flag)
    {
        foreach (var a in args) if (string.Equals(a, flag, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    // ───────── kurulum ─────────

    // Scoped installer UI refresh; install/uninstall destinations stay unchanged.
    static Label CopyLabel(string text, int x, int y, int width, int height, float size, Color color, bool bold)
    {
        return new Label { Text = text, Left = x, Top = y, Width = width, Height = height,
            ForeColor = color, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
            UseMnemonic = false };
    }

    static void ShowInstaller()
    {
        Color ink = Color.FromArgb(23, 31, 49), muted = Color.FromArgb(80, 94, 115);
        Color accent = Color.FromArgb(28, 101, 215), navy = Color.FromArgb(15, 23, 42);
        using (var form = new Form
        {
            Text = T("Iskele · Kurulum"), ClientSize = new Size(740, 552),
            StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false, MinimizeBox = true, BackColor = Color.White,
            Font = new Font("Segoe UI", 10f), AutoScaleMode = AutoScaleMode.Dpi,
            AutoScaleDimensions = new SizeF(96f, 96f)
        })
        {
            // Installer uses the approved logo and native EXE icon.
            form.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            var header = new Panel { Dock = DockStyle.Top, Height = 168, BackColor = navy };
            header.Controls.Add(CopyLabel(ProductName, 112, 25, 244, 48, 28f, Color.White, true));
            header.Controls.Add(CopyLabel(T("Masaüstünüz, sizin düzeniniz."), 34, 96, 310, 26, 12f, Color.FromArgb(205, 217, 239), false));
            var versionLabel = CopyLabel(T("Windows 10 / 11  ·  Sürüm ") + Version, 34, 125, 310, 23, 9f, Color.FromArgb(177, 194, 220), false);
            header.Controls.Add(versionLabel);
            var preview = new PictureBox { Left = 366, Top = 64, Width = 346, Height = 86,
                SizeMode = PictureBoxSizeMode.Zoom, BackColor = navy, TabStop = false,
                AccessibleName = T("Iskele dock önizlemesi") };
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("dock-preview.png"))
            {
                if (stream != null)
                using (var original = Image.FromStream(stream))
                {
                    var crop = new Bitmap(610, 110);
                    using (var g = Graphics.FromImage(crop))
                    {
                        g.Clear(navy);
                        g.DrawImage(original, new Rectangle(0, 0, 610, 110), new Rectangle(520, 130, 610, 110), GraphicsUnit.Pixel);
                    }
                    preview.Image = crop;
                }
            }
            header.Controls.Add(preview);
            using (var brandStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("iskele-brand.png"))
            using (var brandImage = Image.FromStream(brandStream))
            {
                var brand = new PictureBox { Left = 28, Top = 18, Width = 76, Height = 76, SizeMode = PictureBoxSizeMode.Zoom, TabStop = false, Image = new Bitmap(brandImage), AccessibleName = ProductName };
                header.Controls.Add(brand);
                form.Disposed += delegate { brand.Image.Dispose(); };
            }
            var heading = CopyLabel(T("Iskele'yi kurun"), 32, 194, 670, 36, 20f, ink, true);
            var description = CopyLabel(T("Windows görev çubuğunun yerine geçen, widget'lı dock."), 34, 238, 670, 25, 10.5f, muted, false);
            var details = CopyLabel(T("Yalnızca bu kullanıcı için kurulur. Yönetici izni gerekmez."), 34, 279, 670, 24, 10f, ink, false);
            var runtime = CopyLabel(T("Gerekli .NET bileşenleri pakete dahildir."), 34, 307, 670, 24, 10f, muted, false);
            var pathLabel = CopyLabel(T("Kurulum konumu"), 34, 351, 660, 23, 9f, muted, true);
            var path = new TextBox { Text = Root, Left = 34, Top = 379, Width = 672,
                ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White,
                ForeColor = ink, AccessibleName = T("Kurulum konumu"), TabIndex = 0 };
            var launch = new CheckBox { Text = T("Kurulumdan sonra Iskele'yi başlat"), Left = 32, Top = 418,
                Width = 460, Height = 28, Checked = true, ForeColor = ink, TabIndex = 1 };
            var progress = new ProgressBar { Left = 34, Top = 455, Width = 672, Height = 5,
                Visible = false, Style = ProgressBarStyle.Marquee, MarqueeAnimationSpeed = 24 };
            var footer = new Panel { Dock = DockStyle.Bottom, Height = 76, BackColor = Color.FromArgb(245, 247, 251) };
            var license = new LinkLabel { Text = T("Açık kaynak · GPL-3.0"), Left = 34, Top = 28, Width = 240,
                Height = 24, LinkColor = muted, ActiveLinkColor = accent, VisitedLinkColor = muted, TabIndex = 0 };
            license.LinkClicked += delegate { OpenUrl("https://www.gnu.org/licenses/gpl-3.0.html"); };
            var button = new Button { Text = T("Kur / Güncelle"), Left = 514, Top = 16, Width = 192, Height = 44,
                BackColor = accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), Cursor = Cursors.Hand, TabIndex = 1 };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 80, 176);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 64, 145);
            footer.Controls.AddRange(new Control[] { license, button });
            bool busy = false, complete = false;
            var language = new ComboBox { Left = 546, Top = 20, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Dil / Language", TabIndex = 0 };
            var languages = new[] { "zh-CN", "en", "tr" };
            language.Items.AddRange(new object[] { "简体中文", "English", "Türkçe" });
            language.SelectedIndex = Array.IndexOf(languages, Language);
            header.Controls.Add(language);
            language.SelectedIndexChanged += delegate
            {
                var previous = Language;
                Language = languages[language.SelectedIndex];
                TranslateControls(form, previous);
                form.Text = T("Iskele · Kurulum");
                versionLabel.Text = T("Windows 10 / 11  ·  Sürüm ") + Version;
            };
            form.FormClosing += delegate(object sender, FormClosingEventArgs e) { if (busy) e.Cancel = true; };
            button.Click += async delegate
            {
                if (complete)
                {
                    try
                    {
                        if (launch.Checked) Process.Start(new ProcessStartInfo(Path.Combine(Root, AppExe)) { WorkingDirectory = Root });
                        form.Close();
                    }
                    catch (Exception ex) { MessageBox.Show(form, T("Iskele başlatılamadı. Başlat menüsünden tekrar deneyebilirsiniz.") + "\n\n" + ex.Message, ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    return;
                }
                busy = true; button.Enabled = false; launch.Enabled = false; language.Enabled = false;
                button.Text = T("Kuruluyor…"); heading.Text = T("Iskele kuruluyor");
                description.Text = T("Dosyalar hazırlanıyor. Lütfen pencereyi açık tutun.");
                progress.Visible = true;
                try
                {
                    // Preserve an STA thread for WScript.Shell shortcut creation; keep the UI responsive.
                    var completion = new System.Threading.Tasks.TaskCompletionSource<bool>();
                    var worker = new System.Threading.Thread(delegate()
                    {
                        try { Install(); completion.SetResult(true); }
                        catch (Exception ex) { completion.SetException(ex); }
                    });
                    worker.SetApartmentState(System.Threading.ApartmentState.STA);
                    worker.IsBackground = true; worker.Start();
                    await completion.Task;
                    complete = true;
                    heading.Text = T("Iskele kullanıma hazır");
                    description.Text = T("Kurulum tamamlandı. Iskele'yi Başlat menüsünde bulabilirsiniz.");
                    details.Text = T("Kaldırmak için: Iskele Ayarlar > Genel veya Windows Ayarlar > Uygulamalar.");
                    runtime.Text = T("Kurulum başarıyla tamamlandı.");
                    runtime.ForeColor = Color.FromArgb(24, 112, 65);
                    button.Text = T("Tamamla");
                }
                catch (Exception ex)
                {
                    heading.Text = T("Kurulum tamamlanamadı");
                    description.Text = T("Sorunu giderdikten sonra yeniden deneyebilirsiniz.");
                    MessageBox.Show(form, ex.Message, T("Iskele Kurulum"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    button.Text = T("Yeniden dene");
                }
                finally { busy = false; progress.Visible = false; button.Enabled = true; launch.Enabled = true; language.Enabled = true; }
            };
            form.AcceptButton = button;
            form.Controls.AddRange(new Control[] { header, heading, description, details, runtime, pathLabel, path, launch, progress, footer });
            Application.Run(form);
            if (preview.Image != null) preview.Image.Dispose();
        }
    }



    static void Install() { WithSetupLock(InstallCore); }

    static void WithSetupLock(Action action)
    {
        using (var operation = new System.Threading.Mutex(false, @"Local\IskeleCN.Setup"))
        {
            bool acquired = false;
            try
            {
                try { acquired = operation.WaitOne(0); }
                catch (System.Threading.AbandonedMutexException) { acquired = true; }
                if (!acquired) throw new IOException(T("Kurulum zaten çalışıyor."));
                action();
            }
            finally { if (acquired) operation.ReleaseMutex(); }
        }
    }

    static void InstallCore()
    {
        if (Process.GetProcessesByName(ProcessName).Length > 0)
            throw new Exception(T("Iskele şu anda açık. Önce dock'a sağ tıklayıp Çıkış yapın, sonra kurulumu tekrar deneyin."));
        if (Directory.Exists(Root) && (!IsOrdinaryDirectory(Root) || !HasInstallMarker(Root)))
            throw new Exception(T("Beklenmeyen kurulum klasörü; hiçbir şey silinmedi."));
        // Önceki bir oturumdan kalmış görev çubuğu durumu varsa, dosyaların üzerine yazmadan önce geri yükle.
        RestoreTaskbarIfNeeded(Root);
        // Stage the complete payload before replacing any existing version.
        string suffix = Guid.NewGuid().ToString("N");
        string staged = Root + ".staging-" + suffix;
        string previous = Root + ".previous-" + suffix;
        bool replacing = Directory.Exists(Root);
        bool activated = false;
        try
        {
            Extract(staged);
            if (!File.Exists(Path.Combine(staged, AppExe))) throw new IOException(T("Kurulum tamamlanamadı"));
            File.WriteAllText(Path.Combine(staged, ".iskele-language"), Language);
            File.Copy(Application.ExecutablePath, Path.Combine(staged, SetupExe));
            File.WriteAllText(Path.Combine(staged, ".iskele-install"), ProductName + " " + Version);
            if (replacing) Directory.Move(Root, previous);
            Directory.Move(staged, Root);
            activated = true;
            RegisterInstall();
        }
        catch
        {
            if (activated && IsOrdinaryDirectory(Root) && HasInstallMarker(Root)) Directory.Delete(Root, true);
            if (Directory.Exists(previous)) Directory.Move(previous, Root);
            else if (activated)
            {
                File.Delete(StartMenuLink);
                File.Delete(DesktopLink);
                Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false);
            }
            throw;
        }
        finally { if (IsOrdinaryDirectory(staged)) Directory.Delete(staged, true); }
        if (IsOrdinaryDirectory(previous) && HasInstallMarker(previous)) Directory.Delete(previous, true);
    }

    static void RegisterInstall()
    {
        string setup = Path.Combine(Root, SetupExe);
        CreateShortcut(StartMenuLink);
        CreateShortcut(DesktopLink);

        using (var key = Registry.CurrentUser.CreateSubKey(UninstallKey))
        {
            key.SetValue("DisplayName", ProductName);
            key.SetValue("DisplayVersion", Version);
            key.SetValue("Publisher", "Iskele contributors");
            key.SetValue("InstallLocation", Root);
            key.SetValue("DisplayIcon", Path.Combine(Root, AppExe));
            key.SetValue("UninstallString", "\"" + setup + "\" --uninstall");
            key.SetValue("NoModify", 1, RegistryValueKind.DWord);
            key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            key.SetValue("EstimatedSize", (int)(DirectorySize(Root) / 1024), RegistryValueKind.DWord);
            key.SetValue("InstallDate", DateTime.Now.ToString("yyyyMMdd"));
        }
    }

    static void CreateShortcut(string path)
    {
        Type shellType = Type.GetTypeFromProgID("WScript.Shell");
        object shell = Activator.CreateInstance(shellType);
        object link = null;
        try
        {
            link = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { path });
            Type linkType = link.GetType();
            string exe = Path.Combine(Root, AppExe);
            linkType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] { exe });
            linkType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, link, new object[] { Root });
            linkType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, link, new object[] { exe + ",0" });
            linkType.InvokeMember("Description", BindingFlags.SetProperty, null, link, new object[] { ProductName + " Dock" });
            linkType.InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
        }
        finally
        {
            if (link != null) System.Runtime.InteropServices.Marshal.FinalReleaseComObject(link);
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
        }
    }

    // ───────── kaldırma ─────────

    static int StartUninstall(bool confirmed)
    {
        if (!confirmed && MessageBox.Show(T("Iskele bu bilgisayardan kaldırılsın mı?"), ProductName,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return 0;
        // Kurulum klasöründeki kendi dosyamızı silebilmek için geçici bir kopyadan devam ederiz.
        string copy = Path.Combine(Path.GetTempPath(), TemporaryUninstallerPrefix + Guid.NewGuid().ToString("N") + ".exe");
        File.Copy(Application.ExecutablePath, copy);
        try
        {
            using (var child = Process.Start(new ProcessStartInfo(copy, "--remove " + Process.GetCurrentProcess().Id + " --lang=" + Language) { UseShellExecute = false, CreateNoWindow = true }))
                if (child == null) throw new InvalidOperationException(T("Geçersiz kaldırma çağrısı."));
        }
        catch { File.Delete(copy); throw; }
        return 0;
    }

    /// <summary>Iskele'nin kaydettiği görev çubuğu/çalışma alanı durumu duruyorsa "Iskele.exe --restore" ile geri yükler.</summary>
    static void RestoreTaskbarIfNeeded(string root)
    {
        try
        {
            if (!File.Exists(Path.Combine(DataDir, "taskbar-state.txt")) && !File.Exists(Path.Combine(DataDir, "workarea-state.txt"))) return;
            string exe = Path.Combine(root, AppExe);
            if (!File.Exists(exe)) return;
            using (var p = Process.Start(new ProcessStartInfo(exe, "--restore") { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = root }))
                if (p != null) p.WaitForExit(15000);
        }
        catch { }
    }

    static void Remove(string parentArg)
    {
        int parent;
        if (!int.TryParse(parentArg, out parent)) throw new Exception(T("Geçersiz kaldırma çağrısı."));
        try { using (var p = Process.GetProcessById(parent)) p.WaitForExit(10000); }
        catch (ArgumentException) { }

        // Ayarlar'dan kaldırıldıysa Iskele kendini kapatıyor (görev çubuğunu geri getirip); biraz bekle.
        var until = DateTime.UtcNow.AddSeconds(20);
        while (Process.GetProcessesByName(ProcessName).Length > 0 && DateTime.UtcNow < until) System.Threading.Thread.Sleep(250);
        if (Process.GetProcessesByName(ProcessName).Length > 0)
            throw new Exception(T("Iskele hâlâ açık. Dock'a sağ tıklayıp Çıkış yapın, sonra kaldırmayı tekrar deneyin."));

        string canonical = Path.GetFullPath(Root);
        if (!IsOrdinaryDirectory(canonical) || !HasInstallMarker(canonical))
            throw new Exception(T("Beklenmeyen kurulum klasörü; hiçbir şey silinmedi."));
        // Iskele ve bekçisi beklenmedik biçimde kapandıysa görev çubuğu/çalışma alanı durumu geri yüklenmemiş olabilir.
        // Program ve (isteğe bağlı) veriler silinmeden önce mutlaka geri yükle; sonra bunu yapacak kimse kalmaz.
        RestoreTaskbarIfNeeded(canonical);
        Directory.Delete(canonical, true);
        if (File.Exists(StartMenuLink)) File.Delete(StartMenuLink);
        if (File.Exists(DesktopLink)) File.Delete(DesktopLink);
        Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false);
        using (var run = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
        {
            if (run != null) run.DeleteValue(ProductName, false);
        }

        string message = T("Iskele kaldırıldı.");
        if (Directory.Exists(DataDir))
        {
            if (MessageBox.Show(T("Kişisel ayarlarınız, notlarınız ve ekran süresi verileriniz de silinsin mi?") + "\n\n" + DataDir +
                    "\n\n" + T("Hayır derseniz ileride yeniden kurduğunuzda kaldığınız yerden devam edersiniz."),
                    ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                try
                {
                    if (!IsOrdinaryDirectory(DataDir)) throw new IOException(T("Beklenmeyen kurulum klasörü; hiçbir şey silinmedi."));
                    Directory.Delete(DataDir, true);
                    message += T(" Kişisel veriler de silindi.");
                }
                catch (Exception ex) { message += T(" Kişisel veriler silinemedi: ") + ex.Message; }
            }
            else message += T(" Kişisel ayarlar korundu.");
        }
        MessageBox.Show(message, ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    static bool IsTemporaryUninstaller()
    {
        string folder = Path.GetDirectoryName(Application.ExecutablePath);
        string filename = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
        Guid token;
        return string.Equals(folder, Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase) &&
            filename.StartsWith(TemporaryUninstallerPrefix, StringComparison.Ordinal) &&
            Guid.TryParseExact(filename.Substring(TemporaryUninstallerPrefix.Length), "N", out token);
    }

    static bool HasInstallMarker(string directory)
    {
        string marker = Path.Combine(directory, ".iskele-install");
        return File.Exists(marker) && File.ReadAllText(marker).StartsWith(ProductName + " ", StringComparison.Ordinal);
    }

    static bool IsOrdinaryDirectory(string directory)
    {
        return Directory.Exists(directory) && (File.GetAttributes(directory) & FileAttributes.ReparsePoint) == 0;
    }

    static void ScheduleSelfDelete()
    {
        try
        {
            Process.Start(new ProcessStartInfo("cmd.exe", "/c ping 127.0.0.1 -n 3 > nul & del /q \"" + Application.ExecutablePath + "\"")
            { UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        }
        catch { }
    }

    // ───────── yardımcılar ─────────

    static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
    }

    static long DirectorySize(string dir)
    {
        long total = 0;
        try { foreach (var f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories)) total += new FileInfo(f).Length; } catch { }
        return total;
    }

    static void Extract(string target)
    {
        Directory.CreateDirectory(target);
        string prefix = Path.GetFullPath(target).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
            foreach (var entry in zip.Entries)
            {
                string path = Path.GetFullPath(Path.Combine(target, entry.FullName));
                if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) throw new Exception(T("Geçersiz arşiv yolu."));
                if (string.IsNullOrEmpty(entry.Name)) { Directory.CreateDirectory(path); continue; }
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                using (var input = entry.Open()) using (var output = File.Create(path)) input.CopyTo(output);
            }
    }
}
