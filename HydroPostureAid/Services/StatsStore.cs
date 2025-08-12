using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using HydroPostureAid.Models;

namespace HydroPostureAid.Services
{
    internal static class StatsStore
    {
        private static string StatsFile => AppPaths.StatsFile;

        public static Dictionary<string, DailyStats> Load()
        {
            try
            {
                if (!File.Exists(StatsFile)) return new Dictionary<string, DailyStats>();
                var json = File.ReadAllText(StatsFile, Encoding.UTF8);
                using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    var ser = new DataContractJsonSerializer(typeof(Dictionary<string, DailyStats>));
                    return (Dictionary<string, DailyStats>)ser.ReadObject(ms);
                }
            }
            catch { return new Dictionary<string, DailyStats>(); }
        }

        public static void Save(Dictionary<string, DailyStats> map)
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
            using (var ms = new MemoryStream())
            {
                var ser = new DataContractJsonSerializer(typeof(Dictionary<string, DailyStats>));
                ser.WriteObject(ms, map);
                File.WriteAllBytes(StatsFile, ms.ToArray());
            }
        }
    }
}
