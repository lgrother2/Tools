using System;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Windows.Forms;

internal static class BrightnessApp
{
    private static TrackBar slider;
    private static Label valueLabel;
    private static Label statusLabel;
    private static Button dimButton;
    private static ComboBox monitorPicker;
    private static Timer applyTimer;
    private static int lastBrightness = 50;
    private static bool isDimmed;
    private static Label titleLabel;
    private static Label subtitleLabel;
    private static Label brightnessTitleLabel;
    private static Label presetsLabel;
    private static Label languageLabel;
    private static Button languageButton;
    private static string currentLanguage = "tr";
    private static string statusKey = "Reading";
    private static object[] statusArguments = new object[0];

    private static readonly Dictionary<string, string> TurkishText = new Dictionary<string, string>
    {
        { "WindowTitle", "Monit\u00f6r Parlakl\u0131k" },
        { "Title", "Monit\u00f6r Parlakl\u0131\u011f\u0131" },
        { "Subtitle", "Ekran seviyesini h\u0131zl\u0131ca ayarla" },
        { "Brightness", "PARLAKLIK" },
        { "Dim", "Ekran\u0131 karart" },
        { "Restore", "Parlakl\u0131\u011f\u0131 geri y\u00fckle" },
        { "QuickLevels", "HIZLI SEV\u0130YELER" },
        { "Reading", "Ekran parlakl\u0131\u011f\u0131 okunuyor..." },
        { "NoDDC", "DDC/CI ekran bulunamad\u0131. Monit\u00f6r ayarlar\u0131nda DDC/CI a\u00e7\u0131k olmal\u0131." },
        { "MonitorNoBrightness", "Monit\u00f6r parlakl\u0131k bilgisini vermedi. Monit\u00f6r men\u00fcs\u00fcnde DDC/CI ayar\u0131n\u0131 a\u00e7\u0131p tekrar dene." },
        { "Ready", "DDC/CI ba\u011flant\u0131s\u0131 haz\u0131r" },
        { "NoDDCShort", "DDC/CI ekran bulunamad\u0131." },
        { "MonitorNoControl", "Monit\u00f6r parlakl\u0131k denetimini a\u00e7mad\u0131. Monit\u00f6r men\u00fcs\u00fcnde DDC/CI ayar\u0131n\u0131 kontrol et." },
        { "Rejected", "Monit\u00f6r parlakl\u0131k de\u011ferini reddetti." },
        { "BrightnessSet", "Parlakl\u0131k {0}% olarak ayarland\u0131" },
        { "Failed", "Parlakl\u0131k ayarlanamad\u0131" },
        { "ErrorTitle", "Parlakl\u0131k hatas\u0131" },
        { "Language", "Dil" },
        { "ChangeLanguage", "Dili de\u011fi\u015ftir" }
    };

    private static readonly Dictionary<string, string> EnglishText = new Dictionary<string, string>
    {
        { "WindowTitle", "Monitor Brightness" },
        { "Title", "Monitor Brightness" },
        { "Subtitle", "Adjust your screen brightness quickly" },
        { "Brightness", "BRIGHTNESS" },
        { "Dim", "Dim screen" },
        { "Restore", "Restore brightness" },
        { "QuickLevels", "QUICK PRESETS" },
        { "Reading", "Reading monitor brightness..." },
        { "NoDDC", "No DDC/CI monitor found. Enable DDC/CI in your monitor settings." },
        { "MonitorNoBrightness", "The monitor did not provide brightness information. Enable DDC/CI in its menu, then try again." },
        { "Ready", "DDC/CI connection ready" },
        { "NoDDCShort", "No DDC/CI monitor found." },
        { "MonitorNoControl", "The monitor did not enable brightness control. Check DDC/CI in its menu." },
        { "Rejected", "The monitor rejected the brightness value." },
        { "BrightnessSet", "Brightness set to {0}%" },
        { "Failed", "Could not adjust brightness" },
        { "ErrorTitle", "Brightness error" },
        { "Language", "Language" },
        { "ChangeLanguage", "Change language" }
    };

    private static string T(string key)
    {
        string value;
        Dictionary<string, string> text = currentLanguage == "en" ? EnglishText : TurkishText;
        return text.TryGetValue(key, out value) ? value : key;
    }

    private static string FormatText(string key, params object[] arguments)
    {
        return arguments == null || arguments.Length == 0
            ? T(key)
            : String.Format(CultureInfo.InvariantCulture, T(key), arguments);
    }

    private static string LoadLanguage()
    {
        try
        {
            using (RegistryKey settings = Registry.CurrentUser.OpenSubKey(@"Software\KralTools\MonitorBrightness"))
            {
                string saved = settings == null ? null : settings.GetValue("Language") as string;
                if (String.Equals(saved, "en", StringComparison.OrdinalIgnoreCase)) return "en";
                if (String.Equals(saved, "tr", StringComparison.OrdinalIgnoreCase)) return "tr";
            }
        }
        catch { }
        return String.Equals(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, "tr", StringComparison.OrdinalIgnoreCase)
            ? "tr" : "en";
    }

    private static void SaveLanguage()
    {
        try
        {
            using (RegistryKey settings = Registry.CurrentUser.CreateSubKey(@"Software\KralTools\MonitorBrightness"))
                if (settings != null) settings.SetValue("Language", currentLanguage, RegistryValueKind.String);
        }
        catch { }
    }

    private static void ApplyTranslations()
    {
        if (languageButton != null && languageButton.FindForm() != null)
            languageButton.FindForm().Text = T("WindowTitle");
        if (titleLabel != null) titleLabel.Text = T("Title");
        if (subtitleLabel != null) subtitleLabel.Text = T("Subtitle");
        if (brightnessTitleLabel != null) brightnessTitleLabel.Text = T("Brightness");
        if (presetsLabel != null) presetsLabel.Text = T("QuickLevels");
        if (languageLabel != null) languageLabel.Text = T("Language");
        if (languageButton != null)
        {
            languageButton.Text = currentLanguage == "tr" ? "EN" : "TR";
            languageButton.AccessibleName = T("ChangeLanguage");
        }
        if (statusLabel != null) statusLabel.Text = FormatText(statusKey, statusArguments);
        UpdateDimButton();
    }

    private static void SetStatus(string key, params object[] arguments)
    {
        statusKey = key;
        statusArguments = arguments ?? new object[0];
        if (statusLabel != null) statusLabel.Text = FormatText(statusKey, statusArguments);
    }

    private static void UpdateDimButton()
    {
        if (dimButton != null) dimButton.Text = isDimmed ? T("Restore") : T("Dim");
    }

    private static void SwitchLanguage()
    {
        currentLanguage = currentLanguage == "tr" ? "en" : "tr";
        SaveLanguage();
        ApplyTranslations();
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(CreateWindow());
    }

    private static Form CreateWindow()
    {
        currentLanguage = LoadLanguage();
        Form form = new Form();
        form.Text = T("WindowTitle");
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = new Size(500, 535);
        form.MinimumSize = new Size(500, 535);
        form.BackColor = Color.FromArgb(14, 15, 21);
        form.ForeColor = Color.FromArgb(242, 243, 247);
        form.Font = new Font("Segoe UI", 10F);
        form.Icon = CreateAppIcon();

        languageLabel = new Label();
        languageLabel.Text = T("Language");
        languageLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        languageLabel.ForeColor = Color.FromArgb(150, 155, 169);
        languageLabel.TextAlign = ContentAlignment.MiddleRight;
        languageLabel.SetBounds(350, 34, 68, 32);
        form.Controls.Add(languageLabel);

        languageButton = MakeButton(currentLanguage == "tr" ? "EN" : "TR", Color.FromArgb(38, 40, 50), Color.FromArgb(238, 239, 243));
        languageButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        languageButton.SetBounds(426, 34, 44, 32);
        languageButton.Click += delegate { SwitchLanguage(); };
        form.Controls.Add(languageButton);

        Label mark = new Label();
        mark.Text = "\u2600";
        mark.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        mark.ForeColor = Color.FromArgb(255, 209, 102);
        mark.BackColor = Color.FromArgb(47, 41, 27);
        mark.TextAlign = ContentAlignment.MiddleCenter;
        mark.SetBounds(30, 28, 56, 56);
        form.Controls.Add(mark);

        titleLabel = new Label();
        titleLabel.Text = T("Title");
        titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        titleLabel.SetBounds(30, 105, 420, 42);
        form.Controls.Add(titleLabel);

        subtitleLabel = new Label();
        subtitleLabel.Text = T("Subtitle");
        subtitleLabel.ForeColor = Color.FromArgb(150, 155, 169);
        subtitleLabel.SetBounds(33, 151, 420, 25);
        form.Controls.Add(subtitleLabel);

        Panel card = new Panel();
        card.BackColor = Color.FromArgb(23, 25, 33);
        card.SetBounds(30, 205, 440, 220);
        form.Controls.Add(card);

        brightnessTitleLabel = new Label();
        brightnessTitleLabel.Text = T("Brightness");
        brightnessTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        brightnessTitleLabel.ForeColor = Color.FromArgb(157, 163, 178);
        brightnessTitleLabel.SetBounds(22, 20, 170, 24);
        card.Controls.Add(brightnessTitleLabel);

        monitorPicker = new ComboBox();
        monitorPicker.DropDownStyle = ComboBoxStyle.DropDownList;
        monitorPicker.BackColor = Color.FromArgb(32, 34, 44);
        monitorPicker.ForeColor = Color.FromArgb(238, 239, 243);
        monitorPicker.FlatStyle = FlatStyle.Flat;
        monitorPicker.SetBounds(22, 48, 394, 30);
        monitorPicker.SelectedIndexChanged += delegate { if (monitorPicker.SelectedIndex >= 0) ReadBrightness(); };
        card.Controls.Add(monitorPicker);

        valueLabel = new Label();
        valueLabel.Text = "--%";
        valueLabel.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        valueLabel.TextAlign = ContentAlignment.MiddleRight;
        valueLabel.SetBounds(300, 12, 116, 42);
        card.Controls.Add(valueLabel);

        slider = new TrackBar();
        slider.Minimum = 0;
        slider.Maximum = 100;
        slider.TickFrequency = 10;
        slider.SmallChange = 1;
        slider.LargeChange = 10;
        slider.BackColor = card.BackColor;
        slider.SetBounds(18, 83, 400, 52);
        applyTimer = new Timer();
        applyTimer.Interval = 140;
        applyTimer.Tick += delegate { applyTimer.Stop(); SetBrightness(slider.Value); };
        slider.Scroll += delegate
        {
            valueLabel.Text = slider.Value.ToString(CultureInfo.InvariantCulture) + "%";
            applyTimer.Stop();
            applyTimer.Start();
        };
        card.Controls.Add(slider);

        dimButton = MakeButton(T("Dim"), Color.FromArgb(38, 40, 50), Color.FromArgb(238, 239, 243));
        dimButton.SetBounds(22, 150, 394, 44);
        dimButton.Click += delegate
        {
            if (!isDimmed)
            {
                if (slider.Value > 0) lastBrightness = slider.Value;
                if (SetBrightness(0)) { isDimmed = true; UpdateDimButton(); }
            }
            else
            {
                if (SetBrightness(lastBrightness > 0 ? lastBrightness : 50)) { isDimmed = false; UpdateDimButton(); }
            }
        };
        card.Controls.Add(dimButton);

        presetsLabel = new Label();
        presetsLabel.Text = T("QuickLevels");
        presetsLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        presetsLabel.ForeColor = Color.FromArgb(130, 136, 151);
        presetsLabel.SetBounds(32, 440, 150, 20);
        form.Controls.Add(presetsLabel);

        int[] levels = new int[] { 25, 50, 75, 100 };
        for (int i = 0; i < levels.Length; i++)
        {
            int level = levels[i];
            Button preset = MakeButton(level.ToString(CultureInfo.InvariantCulture) + "%", Color.FromArgb(25, 27, 35), Color.FromArgb(198, 202, 213));
            preset.SetBounds(30 + (i * 112), 465, 100, 34);
            preset.Click += delegate { slider.Value = level; valueLabel.Text = level.ToString(CultureInfo.InvariantCulture) + "%"; SetBrightness(level); };
            form.Controls.Add(preset);
        }

        statusLabel = new Label();
        SetStatus("Reading");
        statusLabel.ForeColor = Color.FromArgb(148, 154, 168);
        statusLabel.SetBounds(32, 198, 410, 18);
        card.Controls.Add(statusLabel);

        form.Shown += delegate { ReadBrightness(); };
        return form;
    }

    private static Button MakeButton(string text, Color background, Color foreground)
    {
        Button button = new Button();
        button.Text = text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = background;
        button.ForeColor = foreground;
        button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        return button;
    }

    private static Icon CreateAppIcon()
    {
        Bitmap bitmap = new Bitmap(64, 64);
        using (Graphics graphics = Graphics.FromImage(bitmap))
        using (Brush background = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, 0, 64, 64), Color.FromArgb(103, 60, 190), Color.FromArgb(31, 24, 57), 45F))
        using (Pen frame = new Pen(Color.FromArgb(240, 240, 245), 4F))
        using (Pen stand = new Pen(Color.FromArgb(240, 240, 245), 4F))
        using (Brush sun = new SolidBrush(Color.FromArgb(255, 214, 105)))
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            graphics.FillRectangle(background, new Rectangle(2, 2, 60, 60));
            graphics.DrawRectangle(frame, new Rectangle(13, 13, 38, 27));
            graphics.DrawLine(stand, 32, 41, 32, 49);
            graphics.DrawLine(stand, 23, 51, 41, 51);
            graphics.FillEllipse(sun, 26, 21, 13, 13);
        }
        IntPtr handle = bitmap.GetHicon();
        Icon icon = (Icon)Icon.FromHandle(handle).Clone();
        DestroyIcon(handle);
        bitmap.Dispose();
        return icon;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr icon);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct PhysicalMonitor
    {
        public IntPtr Handle;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DisplayDevice
    {
        public int Size;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
        public int StateFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceId;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MonitorInfo
    {
        public int Size;
        public Rectangle Monitor;
        public Rectangle WorkArea;
        public int Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
    }

    private delegate bool MonitorEnumCallback(IntPtr monitor, IntPtr hdc, IntPtr rect, IntPtr data);

    [DllImport("user32.dll")]
    private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr clip, MonitorEnumCallback callback, IntPtr data);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplayDevices(string device, uint deviceNumber, ref DisplayDevice displayDevice, uint flags);
    [DllImport("dxva2.dll", SetLastError = true)]
    private static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr monitor, out uint count);
    [DllImport("dxva2.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr monitor, uint count, [Out] PhysicalMonitor[] physicalMonitors);
    [DllImport("dxva2.dll", SetLastError = true)]
    private static extern bool GetMonitorBrightness(IntPtr monitor, out uint minimum, out uint current, out uint maximum);
    [DllImport("dxva2.dll", SetLastError = true)]
    private static extern bool SetMonitorBrightness(IntPtr monitor, uint brightness);
    [DllImport("dxva2.dll", SetLastError = true)]
    private static extern bool DestroyPhysicalMonitors(uint count, [In] PhysicalMonitor[] monitors);

    private static List<PhysicalMonitor> EnumeratePhysicalMonitors()
    {
        List<PhysicalMonitor> found = new List<PhysicalMonitor>();
        MonitorEnumCallback callback = delegate(IntPtr monitor, IntPtr hdc, IntPtr rect, IntPtr data)
        {
            uint count;
            if (GetNumberOfPhysicalMonitorsFromHMONITOR(monitor, out count) && count > 0)
            {
                PhysicalMonitor[] items = new PhysicalMonitor[count];
                if (GetPhysicalMonitorsFromHMONITOR(monitor, count, items))
                {
                    string friendlyName = GetFriendlyMonitorName(monitor);
                    if (!String.IsNullOrWhiteSpace(friendlyName))
                        for (int i = 0; i < items.Length; i++) items[i].Description = friendlyName;
                    found.AddRange(items);
                }
            }
            return true;
        };
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, callback, IntPtr.Zero);
        GC.KeepAlive(callback);
        if (found.Count == 1 && String.Equals(found[0].Description, "Generic PnP Monitor", StringComparison.OrdinalIgnoreCase))
        {
            List<string> installedNames = GetInstalledMonitorNames();
            if (installedNames.Count == 1)
            {
                PhysicalMonitor namedMonitor = found[0];
                namedMonitor.Description = installedNames[0];
                found[0] = namedMonitor;
            }
        }
        return found;
    }

    private static List<string> GetInstalledMonitorNames()
    {
        List<string> names = new List<string>();
        using (RegistryKey displayRoot = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\DISPLAY"))
        {
            if (displayRoot == null) return names;
            foreach (string modelKey in displayRoot.GetSubKeyNames())
            {
                using (RegistryKey model = displayRoot.OpenSubKey(modelKey))
                {
                    if (model == null) continue;
                    foreach (string instanceName in model.GetSubKeyNames())
                    using (RegistryKey instance = model.OpenSubKey(instanceName))
                    {
                        if (instance == null) continue;
                        string modelName = ExtractModelName(instance.GetValue("FriendlyName") as string);
                        if (String.IsNullOrWhiteSpace(modelName) || modelName.Length < 4 || modelName.IndexOf("surround", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        string fullName = ManufacturerName(modelKey) + " " + modelName;
                        if (!names.Contains(fullName)) names.Add(fullName);
                    }
                }
            }
        }
        return names;
    }

    private static string GetFriendlyMonitorName(IntPtr monitor)
    {
        MonitorInfo info = new MonitorInfo();
        info.Size = Marshal.SizeOf(typeof(MonitorInfo));
        if (!GetMonitorInfo(monitor, ref info) || String.IsNullOrWhiteSpace(info.DeviceName)) return null;

        DisplayDevice device = new DisplayDevice();
        device.Size = Marshal.SizeOf(typeof(DisplayDevice));
        if (!EnumDisplayDevices(info.DeviceName, 0, ref device, 0) || String.IsNullOrWhiteSpace(device.DeviceId)) return null;

        string[] parts = device.DeviceId.Split('\\');
        if (parts.Length < 3 || !String.Equals(parts[0], "MONITOR", StringComparison.OrdinalIgnoreCase)) return null;
        string modelKey = parts[1];
        string instanceKey = parts[2];
        string basePath = @"SYSTEM\CurrentControlSet\Enum\DISPLAY\" + modelKey;

        using (RegistryKey model = Registry.LocalMachine.OpenSubKey(basePath))
        {
            if (model != null)
            {
                foreach (string instanceName in model.GetSubKeyNames())
                {
                    if (!String.Equals(instanceName, instanceKey, StringComparison.OrdinalIgnoreCase)) continue;
                    using (RegistryKey instance = model.OpenSubKey(instanceName))
                    {
                        if (instance == null) continue;
                        string friendly = instance.GetValue("FriendlyName") as string;
                        string modelName = ExtractModelName(friendly);
                        if (!String.IsNullOrWhiteSpace(modelName)) return ManufacturerName(modelKey) + " " + modelName;
                    }
                }

                // Windows can expose a virtual display instance that differs from the
                // EDID instance. The model key is still the same, so use another
                // installed instance of that exact model as a fallback.
                foreach (string instanceName in model.GetSubKeyNames())
                using (RegistryKey instance = model.OpenSubKey(instanceName))
                {
                    if (instance == null) continue;
                    string modelName = ExtractModelName(instance.GetValue("FriendlyName") as string);
                    if (!String.IsNullOrWhiteSpace(modelName)) return ManufacturerName(modelKey) + " " + modelName;
                }
            }
        }

        return null;
    }

    private static string ExtractModelName(string friendly)
    {
        if (String.IsNullOrWhiteSpace(friendly)) return null;
        int close = friendly.LastIndexOf(')');
        int open = close >= 0 ? friendly.LastIndexOf('(', close) : -1;
        if (open >= 0 && close > open + 1) return friendly.Substring(open + 1, close - open - 1).Trim();
        string[] segments = friendly.Split(';');
        string value = segments[segments.Length - 1].Trim();
        return value.StartsWith("@", StringComparison.Ordinal) ? null : value;
    }

    private static string ManufacturerName(string modelKey)
    {
        if (modelKey.StartsWith("AUS", StringComparison.OrdinalIgnoreCase)) return "ASUS";
        if (modelKey.StartsWith("DEL", StringComparison.OrdinalIgnoreCase)) return "Dell";
        if (modelKey.StartsWith("GSM", StringComparison.OrdinalIgnoreCase)) return "LG";
        if (modelKey.StartsWith("SAM", StringComparison.OrdinalIgnoreCase)) return "Samsung";
        if (modelKey.StartsWith("ACR", StringComparison.OrdinalIgnoreCase)) return "Acer";
        if (modelKey.StartsWith("LEN", StringComparison.OrdinalIgnoreCase)) return "Lenovo";
        return modelKey.Length >= 3 ? modelKey.Substring(0, 3) : modelKey;
    }

    private static void ReleaseMonitors(List<PhysicalMonitor> monitors)
    {
        if (monitors.Count > 0) DestroyPhysicalMonitors((uint)monitors.Count, monitors.ToArray());
    }

    private static void ReadBrightness()
    {
        List<PhysicalMonitor> monitors = EnumeratePhysicalMonitors();
        try
        {
            if (monitors.Count == 0)
            {
                SetStatus("NoDDC");
                statusLabel.ForeColor = Color.FromArgb(255, 132, 147);
                return;
            }
            if (monitorPicker.Items.Count != monitors.Count)
            {
                monitorPicker.Items.Clear();
                foreach (PhysicalMonitor monitor in monitors) monitorPicker.Items.Add(monitor.Description);
                monitorPicker.SelectedIndex = 0;
            }
            int index = Math.Max(0, Math.Min(monitors.Count - 1, monitorPicker.SelectedIndex));
            uint min, current, max;
            if (!GetMonitorBrightness(monitors[index].Handle, out min, out current, out max))
                throw new InvalidOperationException(T("MonitorNoBrightness"));
            int percent = max == min ? 0 : (int)Math.Round((current - min) * 100.0 / (max - min));
            slider.Value = Math.Max(0, Math.Min(100, percent));
            valueLabel.Text = slider.Value.ToString(CultureInfo.InvariantCulture) + "%";
            lastBrightness = slider.Value > 0 ? slider.Value : 50;
            statusLabel.ForeColor = Color.FromArgb(69, 211, 155);
            SetStatus("Ready");
        }
        catch (Exception ex) { ShowError(ex.Message); }
        finally { ReleaseMonitors(monitors); }
    }

    private static bool SetBrightness(int level)
    {
        try
        {
            List<PhysicalMonitor> monitors = EnumeratePhysicalMonitors();
            try
            {
                if (monitors.Count == 0) throw new InvalidOperationException(T("NoDDCShort"));
                int index = Math.Max(0, Math.Min(monitors.Count - 1, monitorPicker.SelectedIndex));
                uint min, current, max;
                if (!GetMonitorBrightness(monitors[index].Handle, out min, out current, out max))
                    throw new InvalidOperationException(T("MonitorNoControl"));
                uint target = min + (uint)Math.Round((max - min) * level / 100.0);
                if (!SetMonitorBrightness(monitors[index].Handle, target))
                    throw new InvalidOperationException(T("Rejected"));
            }
            finally { ReleaseMonitors(monitors); }
            slider.Value = level;
            valueLabel.Text = level.ToString(CultureInfo.InvariantCulture) + "%";
            statusLabel.ForeColor = Color.FromArgb(69, 211, 155);
            SetStatus("BrightnessSet", level);
            return true;
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            return false;
        }
    }

    private static void ShowError(string message)
    {
        statusLabel.ForeColor = Color.FromArgb(255, 132, 147);
        SetStatus("Failed");
        MessageBox.Show(message, T("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
