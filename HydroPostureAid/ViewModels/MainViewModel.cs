using System;
using System.Windows.Input;
using HydroPostureAid.Models;

namespace HydroPostureAid.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private AppSettings _settings;
        public AppSettings Settings { get => _settings; set => Set(ref _settings, value); }

        public ICommand SaveCommand { get; }
        public ICommand SnoozeCommand { get; }
        public ICommand AddReminderCommand { get; }
        public ICommand RemoveReminderCommand { get; }
        public ICommand TestReminderCommand { get; }

        public event Action<AppSettings> SaveRequested;
        public event Action SnoozeRequested;
        public event Action<ReminderItem> TestRequested;

        public MainViewModel(AppSettings settings)
        {
            _settings = settings;
            SaveCommand = new RelayCommand(_ => SaveRequested?.Invoke(Settings));
            SnoozeCommand = new RelayCommand(_ => SnoozeRequested?.Invoke());
            AddReminderCommand = new RelayCommand(_ => AddReminder());
            RemoveReminderCommand = new RelayCommand(r => RemoveReminder(r as ReminderItem));
            TestReminderCommand = new RelayCommand(r => TestRequested?.Invoke(r as ReminderItem), r => r is ReminderItem);
        }

        private void AddReminder()
        {
            Settings.Reminders.Add(new ReminderItem
            {
                Title = "新提醒",
                Message = "在此输入提醒内容…",
                IntervalMinutes = 60,
                Channels = ChannelKind.TrayBalloon | ChannelKind.Sound,
                Category = ReminderCategory.None,
                Enabled = true
            });
            Raise(nameof(Settings));
        }

        private void RemoveReminder(ReminderItem r)
        {
            if (r == null) return;
            Settings.Reminders.Remove(r);
            Raise(nameof(Settings));
        }
    }
}
