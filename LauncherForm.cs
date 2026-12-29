using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Diagnostics;

namespace HaxBallLauncher;

public sealed class LauncherForm : Form
{
    private readonly WebView2 browser = new();
    private readonly Panel topBar = new();
    private readonly Label title = new();
    private readonly Button reload = new();
    private readonly Button fullscreen = new();
    private readonly Button home = new();
    private readonly Label status = new();

    private bool isFullscreen;
    private FormBorderStyle oldBorder;
    private Rectangle oldBounds;

    private const string GameUrl = "https://www.haxball.com/play";

    public LauncherForm()
    {
        Text = "HaxBall Performance Launcher";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600);
        Size = new Size(1440, 900);
        BackColor = Color.FromArgb(13, 16, 22);
        ForeColor = Color.White;
        KeyPreview = true;

        topBar.Dock = DockStyle.Top;
        topBar.Height = 48;
        topBar.Padding = new Padding(12, 6, 10, 6);
        topBar.BackColor = Color.FromArgb(20, 25, 34);

        title.Text = "HAXBALL  /  PERFORMANCE";
        title.AutoSize = true;
        title.ForeColor = Color.FromArgb(95, 205, 255);
        title.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        title.Location = new Point(14, 14);

        home.Text = "JOGAR";
        reload.Text = "RECARREGAR";
        fullscreen.Text = "TELA CHEIA";
        StyleButton(home);
        StyleButton(reload);
        StyleButton(fullscreen);

        home.Width = 82;
        reload.Width = 112;
        fullscreen.Width = 108;

        home.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        reload.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        fullscreen.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        topBar.Controls.Add(title);
        topBar.Controls.Add(home);
        topBar.Controls.Add(reload);
        topBar.Controls.Add(fullscreen);

        status.Dock = DockStyle.Bottom;
        status.Height = 24;
        status.Padding = new Padding(10, 3, 0, 0);
        status.Text = "Preparando ambiente de jogo...";
        status.ForeColor = Color.FromArgb(150, 165, 185);
        status.BackColor = Color.FromArgb(20, 25, 34);

        browser.Dock = DockStyle.Fill;
        browser.DefaultBackgroundColor = Color.FromArgb(13, 16, 22);

        Controls.Add(browser);
        Controls.Add(status);
        Controls.Add(topBar);

        home.Click += (_, _) => Navigate();
        reload.Click += (_, _) => browser.Reload();
        fullscreen.Click += (_, _) => ToggleFullscreen();
        Resize += (_, _) => PositionButtons();
        KeyDown += HandleHotkeys;
        Shown += async (_, _) => await InitializeBrowser();

        PositionButtons();
    }

    private static void StyleButton(Button button)
    {
        button.Height = 30;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(55, 75, 98);
        button.BackColor = Color.FromArgb(29, 39, 52);
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    private void PositionButtons()
    {
        fullscreen.Location = new Point(Math.Max(10, topBar.ClientSize.Width - 120), 9);
        reload.Location = new Point(Math.Max(10, topBar.ClientSize.Width - 240), 9);
        home.Location = new Point(Math.Max(10, topBar.ClientSize.Width - 332), 9);
    }

    private async Task InitializeBrowser()
    {
        try
        {
            string dataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "HaxBallPerformanceLauncher", "WebView2");

            Directory.CreateDirectory(dataDir);

            var options = new CoreWebView2EnvironmentOptions(
                "--disable-frame-rate-limit " +
                "--disable-background-timer-throttling " +
                "--disable-renderer-backgrounding " +
                "--enable-gpu-rasterization");

            var environment = await CoreWebView2Environment.CreateAsync(
                browserExecutableFolder: null,
                userDataFolder: dataDir,
                options: options);

            await browser.EnsureCoreWebView2Async(environment);

            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
            browser.CoreWebView2.Settings.AreDevToolsEnabled = false;
            browser.CoreWebView2.Settings.IsZoomControlEnabled = false;

            browser.CoreWebView2.NavigationStarting += (_, _) =>
                status.Text = "Carregando HaxBall...";

            browser.CoreWebView2.NavigationCompleted += (_, e) =>
                status.Text = e.IsSuccess
                    ? "HaxBall carregado  |  F11: tela cheia  |  Ctrl+R: recarregar"
                    : $"Falha ao carregar a página: {e.WebErrorStatus}";

            browser.CoreWebView2.ProcessFailed += (_, _) =>
                status.Text = "O processo do navegador falhou. Use RECARREGAR para tentar novamente.";

            browser.CoreWebView2.Navigate(GameUrl);
        }
        catch (Exception ex)
        {
            status.Text = "Não foi possível iniciar o WebView2.";
            MessageBox.Show(
                "Não foi possível iniciar o motor WebView2.\n\n" +
                "Instale o Microsoft Edge WebView2 Runtime e abra novamente.\n\n" +
                ex.Message,
                "HaxBall Launcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void HandleHotkeys(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F11)
        {
            ToggleFullscreen();
            e.Handled = true;
        }
        else if (e.Control && e.KeyCode == Keys.R)
        {
            browser.Reload();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Escape && isFullscreen)
        {
            ToggleFullscreen();
            e.Handled = true;
        }
    }

    private void ToggleFullscreen()
    {
        if (!isFullscreen)
        {
            oldBorder = FormBorderStyle;
            oldBounds = Bounds;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            topBar.Visible = false;
            status.Visible = false;
            isFullscreen = true;
        }
        else
        {
            FormBorderStyle = oldBorder;
            WindowState = FormWindowState.Normal;
            Bounds = oldBounds;
            topBar.Visible = true;
            status.Visible = true;
            isFullscreen = false;
        }
    }
}
