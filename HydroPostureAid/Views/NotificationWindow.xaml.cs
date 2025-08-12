using System;
using System.Windows;
using System.Windows.Threading;

namespace HydroPostureAid
{
    public partial class NotificationWindow : Window
    {
        private readonly Action _onRecord; private readonly Action _onS5; private readonly Action _onS10; private readonly Action _onS15;
        public NotificationWindow(string title, string message, Action onRecord = null, Action onSnooze5 = null, Action onSnooze10 = null, Action onSnooze15 = null)
        {
            InitializeComponent();
            TitleBlock.Text = title; MessageBlock.Text = message;
            _onRecord = onRecord; _onS5 = onSnooze5; _onS10 = onSnooze10; _onS15 = onSnooze15;
            Loaded += OnLoaded;
            BtnRecord.Click += (s, e) => { _onRecord?.Invoke(); Close(); };
            BtnS5.Click     += (s, e) => { _onS5?.Invoke();     Close(); };
            BtnS10.Click    += (s, e) => { _onS10?.Invoke();    Close(); };
            BtnS15.Click    += (s, e) => { _onS15?.Invoke();    Close(); };
        }
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var wa = SystemParameters.WorkArea;
            Left = wa.Right - Width - 16; Top = wa.Bottom - Height - 16;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            timer.Tick += (s, a) => { timer.Stop(); Close(); };
            timer.Start();
        }
    }
}
