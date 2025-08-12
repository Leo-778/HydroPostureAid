using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;
using HydroPostureAid.Services;

namespace HydroPostureAid
{
    public partial class StatsWindow : Window
    {
        private readonly StatsService _stats;
        public StatsWindow(StatsService stats)
        {
            InitializeComponent();
            _stats = stats;
            Loaded += (s, e) => Refresh();
            RangeBox.SelectionChanged += (s, e) => Refresh();
            SizeChanged += (s, e) => Refresh();
        }
        private (DateTime start, DateTime end) Range()
        {
            var item = (ComboBoxItem)RangeBox.SelectedItem; var days = int.Parse(item.Tag.ToString());
            var end = DateTime.Today; var start = end.AddDays(1 - days);
            return (start, end);
        }
        private void DrawSeries(Canvas canvas, double[] values)
        {
            canvas.Children.Clear();
            double w = canvas.ActualWidth; if (w <= 0) w = canvas.Width; if (w <= 0) w = 600;
            double h = canvas.ActualHeight; if (h <= 0) h = canvas.Height; if (h <= 0) h = 120;
            var max = Math.Max(1.0, values.Max());
            int n = values.Length; double barW = Math.Max(4, (w - 20) / Math.Max(1, n));
            for (int i = 0; i < n; i++)
            {
                double x = 10 + i * barW;
                double bh = (values[i] / max) * (h - 20);
                var rect = new Rectangle { Width = barW - 4, Height = bh, Fill = new SolidColorBrush(Color.FromRgb(59,130,246)) };
                Canvas.SetLeft(rect, x + 2); Canvas.SetTop(rect, h - 10 - bh);
                canvas.Children.Add(rect);
            }
            var axis = new Line { X1 = 10, X2 = w - 10, Y1 = h - 10, Y2 = h - 10, Stroke = Brushes.Gray, StrokeThickness = 0.5 };
            canvas.Children.Add(axis);
        }
        private void Refresh()
        {
            var (start, end) = Range();
            var data = _stats.GetRange(start, end);
            DrawSeries(WaterChart, data.Select(d => d.WaterMl).ToArray());
            DrawSeries(KegelChart, data.Select(d => (double)d.KegelCount).ToArray());
            DrawSeries(StandChart,  data.Select(d => (double)d.StandMinutes).ToArray());
            Summary.Text = _stats.GenerateReport(start, end);
        }
        private void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            var (start, end) = Range();
            var sfd = new SaveFileDialog { Filter = "CSV 文件 (*.csv)|*.csv", FileName = $"stats_{start:yyyyMMdd}_{end:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == true) _stats.ExportCsv(sfd.FileName, start, end);
        }
        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            var (start, end) = Range();
            var sfd = new SaveFileDialog { Filter = "文本文件 (*.txt)|*.txt", FileName = $"report_{start:yyyyMMdd}_{end:yyyyMMdd}.txt" };
            if (sfd.ShowDialog() == true) System.IO.File.WriteAllText(sfd.FileName, _stats.GenerateReport(start, end));
        }
    }
}
