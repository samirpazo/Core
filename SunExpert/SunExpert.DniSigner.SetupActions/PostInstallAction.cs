using Microsoft.Win32;
using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Diagnostics;
using System.IO;

[RunInstaller(true)]
public partial class PostInstallAction : Installer
{
    private const string REG_KEY = "SunExpertDniSignerHost";

    public override void Commit(IDictionary savedState)
    {
        base.Commit(savedState);

        try
        {
            string targetDir = Context.Parameters["targetdir"];
            if (string.IsNullOrEmpty(targetDir))
                return;

            targetDir = targetDir.TrimEnd('\\').Trim('"');

            string exePath = Path.Combine(targetDir, "SunExpert.DniSignerHost.exe");
            if (!File.Exists(exePath))
                return;

            // 1. Crear clave de inicio (HKCU)
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                key.SetValue(REG_KEY, $"\"{exePath}\"");
            }

            // 2. Crear accesos directos
            CreateShortcut(Environment.GetFolderPath(Environment.SpecialFolder.Startup),
                           exePath, "SunExpert DniSigner Host.lnk");

            CreateShortcut(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                           exePath, "SunExpert DniSigner Host.lnk");

            //////  3.Lanzar la app como USUARIO REAL(no admin)
            //ProcessStartInfo psi = new ProcessStartInfo
            //{
            //    FileName = "explorer.exe",
            //    Arguments = $"/c start \"\" \"{exePath}\"",
            //    UseShellExecute = false,
            //    CreateNoWindow = true
            //};

            //Process.Start(psi);
        }
        catch (Exception ex)
        {
            File.WriteAllText("C:\\dni_installer_log.txt", ex.ToString());
        }
    }


    public override void Uninstall(IDictionary savedState)
    {
        base.Uninstall(savedState);

        try
        {
            // 🔥 1. Quitar auto-inicio del registro
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (key.GetValue(REG_KEY) != null)
                    key.DeleteValue(REG_KEY);
            }

            // 🔥 2. Eliminar accesos directos creados
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);

            DeleteShortcut(desktop, "SunExpert DniSigner Host.lnk");
            DeleteShortcut(startup, "SunExpert DniSigner Host.lnk");
        }
        catch { }
    }

    private void CreateShortcut(string folder, string exePath, string linkName)
    {
        string shortcut = Path.Combine(folder, linkName);

        string script = $@"d
$ws = New-Object -ComObject WScript.Shell
$s = $ws.CreateShortcut('{shortcut}')
$s.TargetPath = '{exePath}'
$s.WorkingDirectory = '{Path.GetDirectoryName(exePath)}'
$s.Save()
";

        ProcessStartInfo psi = new ProcessStartInfo("powershell.exe",
            $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"")
        {
            WindowStyle = ProcessWindowStyle.Hidden,
            CreateNoWindow = true
        };

        Process.Start(psi)?.WaitForExit();
    }

    private void DeleteShortcut(string folder, string linkName)
    {
        string path = Path.Combine(folder, linkName);
        if (File.Exists(path))
            File.Delete(path);
    }
}
