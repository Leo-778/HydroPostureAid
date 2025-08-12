using System.Windows;

namespace HydroPostureAid
{
    public partial class WaterCalculatorWindow : Window
    {
        public WaterCalculatorWindow() { InitializeComponent(); }
        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TbWeight.Text, out var kg) && double.TryParse(TbExercise.Text, out var minutes))
            {
                var ml = kg * 30.0 + minutes * 8.0;
                Result.Text = $"建议：≈ {ml:F0} ml/天";
            }
            else Result.Text = "请输入有效数字";
        }
    }
}
