using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Collections.ObjectModel;
using HydroPostureAid.Models;

namespace HydroPostureAid
{
    internal static class SettingsStore
    {
        public static AppSettings Load()
        {
            AppSettings settings = null;
            try
            {
                var file = AppPaths.SettingsFile;
                if (!File.Exists(file)) return EnsureInitialized(new AppSettings());

                var json = File.ReadAllText(file, Encoding.UTF8);
                using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    var ser = new DataContractJsonSerializer(typeof(AppSettings));
                    settings = (AppSettings)ser.ReadObject(ms);
                }
            }
            catch
            {
                try { settings = MigrateFromOld(); }
                catch { settings = new AppSettings(); }
            }
            return EnsureInitialized(settings);
        }

        private static AppSettings EnsureInitialized(AppSettings s)
        {
            if (s == null) s = new AppSettings();
            if (s.Reminders == null) s.Reminders = new ObservableCollection<ReminderItem>();
            foreach (var r in s.Reminders)
            {
                if (r == null) continue;
                if (r.IntervalMinutes <= 0) r.IntervalMinutes = 60;
                if (r.Title == null) r.Title = string.Empty;
                if (r.Message == null) r.Message = string.Empty;
            }
            if (string.IsNullOrWhiteSpace(s.ActiveStart)) s.ActiveStart = "08:00";
            if (string.IsNullOrWhiteSpace(s.ActiveEnd)) s.ActiveEnd = "22:00";
            if (s.SnoozeMinutes <= 0) s.SnoozeMinutes = 10;
            return s;
        }

        private static AppSettings MigrateFromOld()
        {
            var json = File.ReadAllText(AppPaths.SettingsFile, Encoding.UTF8);
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var ser = new DataContractJsonSerializer(typeof(OldSettings));
                var old = (OldSettings)ser.ReadObject(ms);
                var s = new AppSettings();
                s.Reminders.Clear();
                if (old.Water != null)
                    s.Reminders.Add(new ReminderItem { Title = old.Water.Title, Message = old.Water.Message, IntervalMinutes = old.Water.IntervalMinutes, Channels = HydroPostureAid.Models.ChannelKind.TrayBalloon, Enabled = old.Water.Enabled, Category = HydroPostureAid.Models.ReminderCategory.Water });
                if (old.Stand != null)
                    s.Reminders.Add(new ReminderItem { Title = old.Stand.Title, Message = old.Stand.Message, IntervalMinutes = old.Stand.IntervalMinutes, Channels = HydroPostureAid.Models.ChannelKind.TrayBalloon, Enabled = old.Stand.Enabled, Category = HydroPostureAid.Models.ReminderCategory.Stand });
                if (old.Kegel != null)
                    s.Reminders.Add(new ReminderItem { Title = old.Kegel.Title, Message = old.Kegel.Message, IntervalMinutes = old.Kegel.IntervalMinutes, Channels = HydroPostureAid.Models.ChannelKind.TrayBalloon, Enabled = old.Kegel.Enabled, Category = HydroPostureAid.Models.ReminderCategory.Kegel });
                s.SnoozeMinutes = old.SnoozeMinutes;
                s.ActiveStart = old.ActiveStart; s.ActiveEnd = old.ActiveEnd;
                s.StartWithWindows = old.StartWithWindows; s.MuteUntilUtc = old.MuteUntilUtc;
                return EnsureInitialized(s);
            }
        }

        [DataContract]
        private class OldReminder
        {
            [DataMember] public bool Enabled { get; set; }
            [DataMember] public int IntervalMinutes { get; set; }
            [DataMember] public string Title { get; set; }
            [DataMember] public string Message { get; set; }
        }
        [DataContract]
        private class OldSettings
        {
            [DataMember] public OldReminder Water { get; set; }
            [DataMember] public OldReminder Stand { get; set; }
            [DataMember] public OldReminder Kegel { get; set; }
            [DataMember] public int SnoozeMinutes { get; set; }
            [DataMember] public string ActiveStart { get; set; }
            [DataMember] public string ActiveEnd { get; set; }
            [DataMember] public bool StartWithWindows { get; set; }
            [DataMember] public System.DateTime? MuteUntilUtc { get; set; }
        }

        public static void Save(AppSettings settings)
        {
            settings = EnsureInitialized(settings);
            var dir = AppPaths.DataDirectory;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            using (var ms = new MemoryStream())
            {
                var ser = new DataContractJsonSerializer(typeof(AppSettings));
                ser.WriteObject(ms, settings);
                var json = System.Text.Encoding.UTF8.GetString(ms.ToArray());
                File.WriteAllText(AppPaths.SettingsFile, json, System.Text.Encoding.UTF8);
            }
        }

        public static void ExportTo(string filePath)
        {
            var settings = Load();
            using (var ms = new MemoryStream())
            {
                var ser = new DataContractJsonSerializer(typeof(AppSettings));
                ser.WriteObject(ms, settings);
                File.WriteAllBytes(filePath, ms.ToArray());
            }
        }

        public static void ImportFrom(string filePath)
        {
            var json = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
            using (var ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json)))
            {
                var ser = new DataContractJsonSerializer(typeof(AppSettings));
                var s = (AppSettings)ser.ReadObject(ms);
                Save(s);
            }
        }

        public static void ResetDefaults() => Save(new AppSettings());
    }
}
