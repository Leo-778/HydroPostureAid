using System.IO;
using System.Windows;

namespace HydroPostureAid
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var dir = AppPaths.DataDirectory;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var settings = SettingsStore.Load();
            SettingsStore.Save(settings); // 归一化写回
        }
    }
}
