using System.Windows;
using HydroPostureAid.Models;

namespace HydroPostureAid
{
    public partial class RecordDialog : Window
    {
        private readonly ReminderCategory _cat;
        public double WaterMl { get; private set; }
        public int KegelCount { get; private set; }
        public int StandMinutes { get; private set; }
        public RecordDialog(ReminderCategory cat)
        {
            InitializeComponent();
            _cat = cat;
            switch (cat)
            {
                case ReminderCategory.Water: Lbl.Text = "记录饮水";        Unit.Text = "毫升"; break;
                case ReminderCategory.Kegel: Lbl.Text = "记录提肛次数";    Unit.Text = "次数"; break;
                case ReminderCategory.Stand: Lbl.Text = "记录站立(分钟)"; Unit.Text = "分钟"; break;
                default: Lbl.Text = "记录"; Unit.Text = "值"; break;
            }
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (_cat == ReminderCategory.Water && double.TryParse(Input.Text, out var ml) && ml > 0) { WaterMl = ml; DialogResult = true; return; }
            if (_cat == ReminderCategory.Kegel && int.TryParse(Input.Text, out var kc) && kc > 0)       { KegelCount = kc; DialogResult = true; return; }
            if (_cat == ReminderCategory.Stand && int.TryParse(Input.Text, out var sm) && sm > 0)      { StandMinutes = sm; DialogResult = true; return; }
            MessageBox.Show("请输入有效的数值。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
