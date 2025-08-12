using System;
using System.Drawing;
using System.Windows.Forms;

namespace HydroPostureAid.Services
{
    public class NotificationService : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;

        public event EventHandler ShowMainWindowRequested;
        public event EventHandler SnoozeRequested;
        public event EventHandler ExitRequested;

        public NotificationService()
        {
            _notifyIcon = new NotifyIcon();
            _notifyIcon.Visible = true;
            _notifyIcon.Text = "HydroPostureAid";
            _notifyIcon.Icon = SystemIcons.Information;

            var cm = new ContextMenuStrip();
            cm.Items.Add("打开设置(&O)", null, (s, e) => ShowMainWindowRequested?.Invoke(this, EventArgs.Empty));
            cm.Items.Add("小憩 10 分钟", null, (s, e) => SnoozeRequested?.Invoke(this, EventArgs.Empty));
            cm.Items.Add(new ToolStripSeparator());
            cm.Items.Add("退出(&X)", null, (s, e) => ExitRequested?.Invoke(this, EventArgs.Empty));
            _notifyIcon.ContextMenuStrip = cm;

            _notifyIcon.DoubleClick += (s, e) => ShowMainWindowRequested?.Invoke(this, EventArgs.Empty);
        }

        public void ShowBalloon(string title, string message, int timeoutMs = 5000)
        {
            try
            {
                _notifyIcon.BalloonTipTitle = title;
                _notifyIcon.BalloonTipText = message;
                _notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
                _notifyIcon.ShowBalloonTip(timeoutMs);
            }
            catch { }
        }

        public void Dispose()
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
        }
    }
}
