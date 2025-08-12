using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using HydroPostureAid.Models;

namespace HydroPostureAid.Services
{
    public class StatsService
    {
        private readonly Dictionary<string, DailyStats> _map;
        private DateTime _lastStandUtc = DateTime.UtcNow;

        public StatsService()
        {
            _map = StatsStore.Load();
            var last = _map.Values.Where(x => x.StandMinutes > 0).OrderByDescending(x => x.Date).FirstOrDefault();
            if (last != null) _lastStandUtc = last.Date.Date.AddHours(12);
        }

        private static string Key(DateTime d) => d.ToString("yyyy-MM-dd");
        private DailyStats Day(DateTime d)
        {
            var k = Key(d.Date);
            if (!_map.TryGetValue(k, out var s))
            {
                s = new DailyStats { Date = d.Date };
                _map[k] = s;
            }
            return s;
        }
        public void AddWater(double ml)  { if (ml   > 0) { Day(DateTime.Now).WaterMl     += ml;      StatsStore.Save(_map); } }
        public void AddKegel(int count)  { if (count> 0) { Day(DateTime.Now).KegelCount  += count;   StatsStore.Save(_map); } }
        public void AddStand(int minutes){ if (minutes>0){ Day(DateTime.Now).StandMinutes+= minutes; _lastStandUtc=DateTime.UtcNow; StatsStore.Save(_map);} }

        public double HoursSinceLastStand() => (DateTime.UtcNow - _lastStandUtc).TotalHours;

        public List<DailyStats> GetRange(DateTime start, DateTime end)
        {
            var list = new List<DailyStats>();
            for (var d = start.Date; d <= end.Date; d = d.AddDays(1))
            {
                var k = Key(d);
                list.Add(_map.TryGetValue(k, out var s) ? s : new DailyStats { Date = d });
            }
            return list;
        }
        public void ExportCsv(string path, DateTime start, DateTime end)
        {
            var rows = GetRange(start, end).Select(s => string.Join(",", new[]{
                s.Date.ToString("yyyy-MM-dd"),
                s.WaterMl.ToString(CultureInfo.InvariantCulture),
                s.KegelCount.ToString(CultureInfo.InvariantCulture),
                s.StandMinutes.ToString(CultureInfo.InvariantCulture)
            }));
            var csv = "Date,Water(ml),Kegel(count),Stand(min)\r\n" + string.Join("\r\n", rows);
            File.WriteAllText(path, csv, Encoding.UTF8);
        }
        public string GenerateReport(DateTime start, DateTime end)
        {
            var data = GetRange(start, end);
            var days = Math.Max(1, (end.Date - start.Date).Days + 1);
            var totalWater = data.Sum(x => x.WaterMl);
            var totalKegel = data.Sum(x => x.KegelCount);
            var totalStand = data.Sum(x => x.StandMinutes);
            var avgWater = totalWater / days;
            var avgKegel = (double)totalKegel / days;
            var avgStand = (double)totalStand / days;
            var sb = new StringBuilder();
            sb.AppendLine($"报告区间: {start:yyyy-MM-dd} ~ {end:yyyy-MM-dd}");
            sb.AppendLine($"总饮水: {totalWater:F0} ml (日均 {avgWater:F0} ml)");
            sb.AppendLine($"提肛总次数: {totalKegel} (日均 {avgKegel:F1})");
            sb.AppendLine($"站立/活动总时长: {totalStand} 分钟 (日均 {avgStand:F1} 分钟)");
            if (HoursSinceLastStand() >= 4) sb.AppendLine("⚠ 当前已连续久坐≥4小时，建议立即起身活动。");
            return sb.ToString();
        }
    }
}
