using System;
using System.Runtime.Serialization;

namespace HydroPostureAid.Models
{
    [Flags]
    [DataContract]
    public enum ChannelKind
    {
        [EnumMember] None = 0,
        [EnumMember] TrayBalloon = 1,
        [EnumMember] Dialog = 2,
        [EnumMember] TaskbarFlash = 4,
        [EnumMember] Sound = 8
    }
}
