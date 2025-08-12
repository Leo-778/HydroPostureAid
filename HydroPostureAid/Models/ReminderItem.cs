using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace HydroPostureAid.Models
{
    [DataContract]
    public class ReminderItem : INotifyPropertyChanged
    {
        [DataMember] public Guid Id { get; set; } = Guid.NewGuid();
        [DataMember] public bool Enabled { get; set; } = true;
        [DataMember] public string Title { get; set; } = string.Empty;
        [DataMember] public string Message { get; set; } = string.Empty;
        [DataMember] public int IntervalMinutes { get; set; } = 60;
        [DataMember] public ChannelKind Channels { get; set; } = ChannelKind.TrayBalloon;
        [DataMember] public ReminderCategory Category { get; set; } = ReminderCategory.None;

        public System.DateTime LastTriggeredUtc { get; set; } = System.DateTime.UtcNow - System.TimeSpan.FromMinutes(60);

        public bool UseTray { get => Channels.HasFlag(ChannelKind.TrayBalloon); set { Toggle(ChannelKind.TrayBalloon, value); } }
        public bool UseDialog { get => Channels.HasFlag(ChannelKind.Dialog); set { Toggle(ChannelKind.Dialog, value); } }
        public bool UseFlash { get => Channels.HasFlag(ChannelKind.TaskbarFlash); set { Toggle(ChannelKind.TaskbarFlash, value); } }
        public bool UseSound { get => Channels.HasFlag(ChannelKind.Sound); set { Toggle(ChannelKind.Sound, value); } }

        private void Toggle(ChannelKind flag, bool on)
        {
            if (on) Channels |= flag; else Channels &= ~flag;
            Raise(nameof(Channels));
            Raise(nameof(UseTray)); Raise(nameof(UseDialog)); Raise(nameof(UseFlash)); Raise(nameof(UseSound));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void Raise([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
