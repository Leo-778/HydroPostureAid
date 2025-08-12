using System;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Threading;
using HydroPostureAid.Models;

namespace HydroPostureAid.Services
{
    public sealed class ReminderService : IDisposable
    {
        private readonly DispatcherTimer _tick;
        private readonly NotificationService _notify;
        private readonly Func<Window> _mainWindowAccessor;
        private readonly StatsService _stats;
        private AppSettings _settings;

        public ReminderService(AppSettings settings, NotificationService notify, Func<Window> mainWindowAccessor, StatsService stats)
        {
            _settings = settings ?? new AppSettings();
            if (_settings.Reminders == null) _settings.Reminders = new System.Collections.ObjectModel.ObservableCollection<ReminderItem>();
            _notify = notify;
            _mainWindowAccessor = mainWindowAccessor;
            _stats = stats;

            var now = DateTime.UtcNow;
            foreach (var r in _settings.Reminders) r.LastTriggeredUtc = now - TimeSpan.FromMinutes(r.IntervalMinutes);

            _tick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _tick.Tick += OnTick;
            _tick.Start();
        }

        public void UpdateSettings(AppSettings s)
        {
            _settings = s ?? new AppSettings();
            if (_settings.Reminders == null) _settings.Reminders = new System.Collections.ObjectModel.ObservableCollection<ReminderItem>();
        }

        private bool WithinActiveHours(DateTime localNow)
        {
            var start = _settings.ActiveStartTime;
            var end = _settings.ActiveEndTime;
            var t = localNow.TimeOfDay;
            return (start <= end) ? (t >= start && t <= end) : (t >= start || t <= end);
        }

        private void OnTick(object sender, EventArgs e)
        {
            var utcNow = DateTime.UtcNow;
            var localNow = utcNow.ToLocalTime();
            if (!WithinActiveHours(localNow)) return;
            if (_settings.MuteUntilUtc.HasValue && utcNow < _settings.MuteUntilUtc.Value) return;

            foreach (var r in _settings.Reminders.Where(x => x.Enabled))
            {
                if ((utcNow - r.LastTriggeredUtc) >= TimeSpan.FromMinutes(r.IntervalMinutes))
                {
                    r.LastTriggeredUtc = utcNow;
                    Dispatch(r);
                }
            }

            if (_stats != null && _stats.HoursSinceLastStand() >= 4)
            {
                _notify.ShowBalloon("久坐预警", "已连续久坐超过4小时，建议立即起身活动。");
                var mw = _mainWindowAccessor?.Invoke();
                if (mw != null) TaskbarFlasher.Flash(mw, 8);
            }
        }

        public void SnoozeAll()
        {
            _settings.MuteUntilUtc = DateTime.UtcNow.AddMinutes(_settings.SnoozeMinutes);
            SettingsStore.Save(_settings);
        }

        public void Snooze(ReminderItem r, int minutes)
        {
            if (r == null || minutes <= 0) return;
            var eff = Math.Max(1, Math.Min(minutes, r.IntervalMinutes));
            r.LastTriggeredUtc = DateTime.UtcNow - TimeSpan.FromMinutes(r.IntervalMinutes - eff);
        }

        public void NotifyOnce(ReminderItem r) => Dispatch(r);

        private void Dispatch(ReminderItem r)
        {
            if (r.Channels.HasFlag(ChannelKind.TrayBalloon))
                _notify.ShowBalloon(r.Title, r.Message);

            if (r.Channels.HasFlag(ChannelKind.Dialog))
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    var w = new NotificationWindow(r.Title, r.Message,
                        onRecord: () => ShowRecordDialogAndLog(r),
                        onSnooze5: () => Snooze(r, 5),
                        onSnooze10: () => Snooze(r, 10),
                        onSnooze15: () => Snooze(r, 15));
                    w.Show();
                });
            }

            if (r.Channels.HasFlag(ChannelKind.TaskbarFlash))
            {
                var mw = _mainWindowAccessor?.Invoke();
                if (mw != null) TaskbarFlasher.Flash(mw, 6);
            }

            if (r.Channels.HasFlag(ChannelKind.Sound))
            {
                try { SystemSounds.Asterisk.Play(); } catch { }
            }
        }

        private void ShowRecordDialogAndLog(ReminderItem r)
        {
            if (_stats == null) return;
            var dlg = new RecordDialog(r.Category);
            if (dlg.ShowDialog() == true)
            {
                switch (r.Category)
                {
                    case ReminderCategory.Water: _stats.AddWater(dlg.WaterMl); break;
                    case ReminderCategory.Kegel: _stats.AddKegel(dlg.KegelCount); break;
                    case ReminderCategory.Stand: _stats.AddStand(dlg.StandMinutes); break;
                    default: break;
                }
            }
        }

        public void Dispose() => _tick.Stop();
    }
}
