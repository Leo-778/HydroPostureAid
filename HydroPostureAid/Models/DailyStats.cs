using System;
using System.Runtime.Serialization;

namespace HydroPostureAid.Models
{
    [DataContract]
    public class DailyStats
    {
        [DataMember] public DateTime Date { get; set; }
        [DataMember] public double WaterMl { get; set; }
        [DataMember] public int KegelCount { get; set; }
        [DataMember] public int StandMinutes { get; set; }
    }
}
