
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HaxBallLauncher;

public sealed class LauncherForm : Form
{
    private readonly Button play = new();
    private readonly Button exit = new();
    private readonly Label title = new();
    private readonly Label status = new();

    private string? ironPath;

    private const string GameUrl = "https://www.haxball.com/play";

    public LauncherForm()
    {
        Text = "HaxBall Performance Launcher";
        Size = new Size(520, 280);
        MinimumSize = new Size(520, 280);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(13, 16, 22);
        ForeColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        title.Text = "HAXBALL PERFORMANCE";
        title.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(95, 205, 255);
        title.AutoSize = true;
        title.Location = new Point(95, 35);

        play.Text = "JOGAR HAXBALL";
        play.Size = new Size(190, 48);
        play.Location = new Point(155, 105);
        StyleButton(play);

        exit.Text = "SAIR";
        exit.Size = new Size(190, 38);
        exit.Location = new Point(155, 165);
        StyleButton(exit);

        status.Text = "Localizando SRWare Iron...";
        status.AutoSize = true;
        status.ForeColor = Color.FromArgb(150, 165, 185);
        status.Location = new Point(150, 220);

        Controls.Add(title);
        Controls.Add(play);
        Controls.Add(exit);
        Controls.Add(status);

        play.Click += (_, _) => LaunchIron();
        exit.Click += (_, _) => Close();

        Shown += (_, _) => FindIron();
    }

    private static void StyleButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor =
            Color.FromArgb(55, 75, 98);

        button.BackColor = Color.FromArgb(29, 39, 52);
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    // LOCALIZAR O SRWARE IRON
    private void FindIron()
    {
        string[] paths =
        {
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ProgramFiles),
                "SRWare Iron", "iron.exe"),

            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ProgramFilesX86),
                "SRWare Iron", "iron.exe"),

            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SRWare Iron", "iron.exe"),

            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "Programs", "SRWare Iron", "iron.exe")
        };

        foreach (string path in paths)
        {
            if (File.Exists(path))
            {
                ironPath = path;
                status.Text = "SRWare Iron encontrado!";
                return;
            }
        }

        status.Text = "Selecione o arquivo iron.exe.";
    }

    // ABRIR O HAXBALL NO SRWARE IRON
    private void LaunchIron()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ironPath) ||
                !File.Exists(ironPath))
            {
                using OpenFileDialog dialog = new();

                dialog.Title = "Selecione o executável SRWare Iron";
                dialog.Filter = "SRWare Iron (iron.exe)|iron.exe";
                dialog.CheckFileExists = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                ironPath = dialog.FileName;
            }

            ProcessStartInfo startInfo = new()
            {
                FileName = ironPath,
                WorkingDirectory = Path.GetDirectoryName(ironPath)!,
                UseShellExecute = false,
                CreateNoWindow = false
            };

            startInfo.ArgumentList.Add("--new-window");
            startInfo.ArgumentList.Add("--start-maximized");
            startInfo.ArgumentList.Add(GameUrl);

            Process? process = Process.Start(startInfo);

            if (process == null)
                throw new Exception(
                    "O Windows não conseguiu iniciar o SRWare Iron.");

            status.Text = "HaxBall iniciado no SRWare Iron!";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao abrir SRWare Iron:\n\n" + ex.Message,
                "HaxBall Launcher",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
