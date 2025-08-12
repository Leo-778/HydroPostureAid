using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace HydroPostureAid.Models
{
    [DataContract]
    public class AppSettings
    {
        [DataMember]
        public ObservableCollection<ReminderItem> Reminders { get; set; } = new ObservableCollection<ReminderItem>
        {
            new ReminderItem{ Title="喝水", Message="请补充 200–300 ml 清水。", IntervalMinutes=45, Channels=ChannelKind.TrayBalloon | ChannelKind.Dialog | ChannelKind.Sound, Category=ReminderCategory.Water },
            new ReminderItem{ Title="久坐提醒", Message="起身活动 2–3 分钟，放松颈肩。", IntervalMinutes=60, Channels=ChannelKind.TrayBalloon | ChannelKind.Dialog | ChannelKind.TaskbarFlash, Category=ReminderCategory.Stand },
            new ReminderItem{ Title="提肛训练", Message="做 10 次收缩-放松，每次 3–5 秒。", IntervalMinutes=120, Channels=ChannelKind.TrayBalloon | ChannelKind.Dialog, Category=ReminderCategory.Kegel }
        };

        [DataMember] public int SnoozeMinutes { get; set; } = 10;
        [DataMember] public string ActiveStart { get; set; } = "08:00";
        [DataMember] public string ActiveEnd { get; set; } = "22:00";
        [DataMember] public bool StartWithWindows { get; set; } = false;
        [DataMember] public System.DateTime? MuteUntilUtc { get; set; } = null;

        public System.TimeSpan ActiveStartTime => System.TimeSpan.Parse(ActiveStart);
        public System.TimeSpan ActiveEndTime => System.TimeSpan.Parse(ActiveEnd);
    }
}
