using System.IO;

namespace HydroPostureAid
{
    internal static class AppPaths
    {
        public static string DataDirectory => System.IO.Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
            "HydroPostureAid");

        public static string SettingsFile => System.IO.Path.Combine(DataDirectory, "settings.json");
        public static string StatsFile => System.IO.Path.Combine(DataDirectory, "stats.json");
        public static string LogFile => System.IO.Path.Combine(DataDirectory, "app.log");
    }
}
