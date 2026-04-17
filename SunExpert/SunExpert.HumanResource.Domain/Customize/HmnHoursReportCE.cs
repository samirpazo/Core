using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnHoursReportCE
    {
        public int HrtID { get; set; }
        public int? HrtWeek { get; set; }
        public DateTime? HrtDate { get; set; }
        public string HrtDay { get; set; }
        public string HrtDocument { get; set; }
        public string HrtWorker { get; set; }
        public string HrtArea { get; set; }
        public string HrtStatus { get; set; }
        public string HrtSchedule { get; set; }
        public DateTime? HrtDateEntry { get; set; }
        public TimeSpan? HrtEntryHours { get; set; }
        public TimeSpan? HrtEntryDialing { get; set; }
        public DateTime? HrtDateExit { get; set; }
        public TimeSpan? HrtExitHours { get; set; }
        public TimeSpan? HrtExitDialing { get; set; }
        public TimeSpan? HrtGrossHours { get; set; }
        public TimeSpan? HrtRefreshment { get; set; }
        public TimeSpan? HrtTotalHours { get; set; }
        public string HrtObservation { get; set; }
        public string EMAIL { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

    }
}
