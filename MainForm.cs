using Microsoft.Web.WebView2.Core;

namespace NightCamp;

internal sealed class MainForm : Form
{
    private const string GameUrl = "https://play.nightcamp.app";
    private const int PreviousKeyStateMask = 1 << 30;

    private readonly Panel _browserHost = new() { Dock = DockStyle.Fill };
    private readonly ToolStrip _toolbar = new() { GripStyle = ToolStripGripStyle.Hidden };
    private readonly ToolStripStatusLabel _statusLabel = new("กำลังเริ่มเกม...");
    private readonly StatusStrip _statusBar = new();
    private CoreWebView2Controller? _browserController;
    private bool _isFullscreen;
    private FormBorderStyle _previousBorderStyle;
    private FormWindowState _previousWindowState;
    private Rectangle _previousBounds;

    public MainForm()
    {
        Text = "Night Camp";
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            ?? throw new InvalidOperationException("Night Camp.exe does not contain an application icon.");
        ShowIcon = true;
        ShowInTaskbar = true;
        Width = 1280;
        Height = 800;
        MinimumSize = new Size(800, 500);
        KeyPreview = true;

        BuildToolbar();
        _statusBar.Items.Add(_statusLabel);
        Controls.Add(_browserHost);
        Controls.Add(_statusBar);
        Controls.Add(_toolbar);

        _browserHost.Resize += (_, _) => UpdateBrowserBounds();
        FormClosed += (_, _) => _browserController?.Close();
        KeyDown += HandleKeyDown;
        Shown += async (_, _) => await InitializeBrowserAsync();
    }

    private void BuildToolbar()
    {
        var backButton = new ToolStripButton("ย้อนกลับ");
        backButton.Click += (_, _) =>
        {
            if (_browserController?.CoreWebView2.CanGoBack == true)
            {
                _browserController.CoreWebView2.GoBack();
            }
        };

        var reloadButton = new ToolStripButton("รีโหลด");
        reloadButton.Click += (_, _) => _browserController?.CoreWebView2.Reload();

        var fullscreenButton = new ToolStripButton("เต็มจอ (F11)");
        fullscreenButton.Click += (_, _) => ToggleFullscreen();

        _toolbar.Items.Add(backButton);
        _toolbar.Items.Add(reloadButton);
        _toolbar.Items.Add(new ToolStripSeparator());
        _toolbar.Items.Add(fullscreenButton);
    }

    private async Task InitializeBrowserAsync()
    {
        try
        {
            var userDataDirectory = Path.Combine(AppContext.BaseDirectory, "BrowserData");
            Directory.CreateDirectory(userDataDirectory);

            var environment = await CoreWebView2Environment.CreateAsync(
                userDataFolder: userDataDirectory);
            _browserController = await environment.CreateCoreWebView2ControllerAsync(
                _browserHost.Handle);
            _browserController.IsVisible = true;
            _browserController.Bounds = _browserHost.ClientRectangle;
            _browserController.AcceleratorKeyPressed += HandleAcceleratorKeyPressed;
            var coreWebView2 = _browserController.CoreWebView2;

            coreWebView2.Settings.IsStatusBarEnabled = false;
            coreWebView2.Settings.AreDevToolsEnabled = false;
            coreWebView2.NavigationStarting += (_, _) => _statusLabel.Text = "กำลังโหลดเกม...";
            coreWebView2.NavigationCompleted += (_, args) =>
            {
                _statusLabel.Text = args.IsSuccess
                    ? "พร้อมเล่น"
                    : $"โหลดหน้าเว็บไม่สำเร็จ ({args.WebErrorStatus})";
            };

            coreWebView2.Navigate(GameUrl);
            _browserController.MoveFocus(CoreWebView2MoveFocusReason.Programmatic);
        }
        catch (Exception exception)
        {
            _statusLabel.Text = "เริ่ม WebView2 ไม่สำเร็จ";
            MessageBox.Show(
                this,
                $"ไม่สามารถเริ่ม Night Camp ได้ ตรวจสอบว่า WebView2 Runtime ติดตั้งอยู่ใน Windows และโฟลเดอร์ BrowserData ข้างไฟล์ EXE เขียนข้อมูลได้\n\n{exception.Message}",
                "Night Camp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void HandleAcceleratorKeyPressed(
        object? sender,
        CoreWebView2AcceleratorKeyPressedEventArgs args)
    {
        if (args.KeyEventKind is not (
                CoreWebView2KeyEventKind.KeyDown or
                CoreWebView2KeyEventKind.SystemKeyDown))
        {
            return;
        }

        var isInitialPress = (args.KeyEventLParam & PreviousKeyStateMask) == 0;
        if (args.VirtualKey == (uint)Keys.F11)
        {
            args.Handled = true;
            if (isInitialPress)
            {
                BeginInvoke(ToggleFullscreen);
            }
        }
        else if (args.VirtualKey == (uint)Keys.Escape && _isFullscreen)
        {
            args.Handled = true;
            if (isInitialPress)
            {
                BeginInvoke(ToggleFullscreen);
            }
        }
    }

    private void HandleKeyDown(object? sender, KeyEventArgs args)
    {
        if (args.KeyCode == Keys.F11)
        {
            ToggleFullscreen();
            args.Handled = true;
            args.SuppressKeyPress = true;
        }
        else if (args.KeyCode == Keys.Escape && _isFullscreen)
        {
            ToggleFullscreen();
            args.Handled = true;
            args.SuppressKeyPress = true;
        }
    }

    private void UpdateBrowserBounds()
    {
        if (_browserController is not null)
        {
            _browserController.Bounds = _browserHost.ClientRectangle;
        }
    }

    private void ToggleFullscreen()
    {
        if (!_isFullscreen)
        {
            _previousBorderStyle = FormBorderStyle;
            _previousWindowState = WindowState;
            _previousBounds = Bounds;

            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            _toolbar.Visible = false;
            _statusBar.Visible = false;
            _isFullscreen = true;
            return;
        }

        WindowState = FormWindowState.Normal;
        FormBorderStyle = _previousBorderStyle;
        Bounds = _previousBounds;
        WindowState = _previousWindowState;
        _toolbar.Visible = true;
        _statusBar.Visible = true;
        _isFullscreen = false;
    }
}
