using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using Microsoft.Win32;
using HydroPostureAid.Models;
using HydroPostureAid.Services;
using HydroPostureAid.ViewModels;

namespace HydroPostureAid
{
    public partial class MainWindow : Window
    {
        private readonly NotificationService _notify;
        private readonly ReminderService _reminders;
        private readonly StatsService _stats;
        private readonly MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();

            var settings = SettingsStore.Load();
            _notify = new NotificationService();
            _stats = new StatsService();
            _reminders = new ReminderService(settings, _notify, () => this, _stats);

            _notify.ShowMainWindowRequested += (s, e) => { Show(); Activate(); WindowState = WindowState.Normal; };
            _notify.SnoozeRequested += (s, e) => _reminders.SnoozeAll();
            _notify.ExitRequested += (s, e) => RealExit();

            _vm = new MainViewModel(settings);
            _vm.SaveRequested += SaveSettings;
            _vm.SnoozeRequested += () => _reminders.SnoozeAll();
            _vm.TestRequested += r => _reminders.NotifyOnce(r);
            DataContext = _vm;

            TryUpdateAutoStart(settings.StartWithWindows);
        }

        private void SaveSettings(AppSettings s)
        {
            SettingsStore.Save(s);
            _reminders.UpdateSettings(s);
            TryUpdateAutoStart(s.StartWithWindows);
            _notify.ShowBalloon("设置已保存", "提醒策略已更新");
        }

        private void TryUpdateAutoStart(bool enable)
        {
            try
            {
                const string RUN_KEY = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                using (var key = Registry.CurrentUser.OpenSubKey(RUN_KEY, true))
                {
                    var exe = Assembly.GetExecutingAssembly().Location;
                    if (enable) key.SetValue("HydroPostureAid", '"' + exe + '"');
                    else key.DeleteValue("HydroPostureAid", false);
                }
            }
            catch { }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (e != null)
            {
                e.Cancel = true;
                Hide();
                //_notify.ShowBalloon("HydroPostureAid", "程序已最小化到托盘。右键图标可退出。");
            }
        }

        private void RealExit()
        {
            Closing -= OnClosing;
            _notify.Dispose();
            Application.Current.Shutdown();
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            this.Close();
        }

        private void MinimizeToTray_Click(object sender, RoutedEventArgs e) => Hide();

        private void OpenStats_Click(object sender, RoutedEventArgs e)
        {
            var w = new StatsWindow(_stats) { Owner = this };
            w.Show();
        }
        private void OpenWaterCalc_Click(object sender, RoutedEventArgs e)
        {
            var w = new WaterCalculatorWindow { Owner = this };
            w.ShowDialog();
        }
        private void Import_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new Microsoft.Win32.OpenFileDialog{ Filter = "配置文件 (*.json)|*.json" };
            if (ofd.ShowDialog() == true)
            {
                SettingsStore.ImportFrom(ofd.FileName);
                var s = SettingsStore.Load();
                _vm.Settings = s;
                _reminders.UpdateSettings(s);
                _notify.ShowBalloon("导入成功", "已应用新配置");
            }
        }
        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new Microsoft.Win32.SaveFileDialog{ Filter = "配置文件 (*.json)|*.json", FileName = "HydroPostureAid.settings.json" };
            if (sfd.ShowDialog() == true)
            {
                SettingsStore.ExportTo(sfd.FileName);
                _notify.ShowBalloon("导出成功", sfd.FileName);
            }
        }
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SettingsStore.ResetDefaults();
            var s = SettingsStore.Load();
            _vm.Settings = s; _reminders.UpdateSettings(s);
            _notify.ShowBalloon("已重置", "配置重置为默认");
        }
    }
}
