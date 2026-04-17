using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnScheduleWorkerFromDatesCE
    {
        public DateTime ScheduleDate { get; set; }
        public byte RangeDay { get; set; }
        public string DayName { get; set; }
        public string DayStatus { get; set; }
        public DateTime? ILAB_SddHourBegin { get; set; }
        public DateTime? ILAB_SddHourEnd { get; set; }
        public DateTime? HLAB_SddHourBegin { get; set; }
        public DateTime? HLAB_SddHourEnd { get; set; }
        public DateTime? HREF_SddHourBegin { get; set; }
        public DateTime? HREF_SddHourEnd { get; set; }
        public decimal HoursRequired { get; set; }
        public decimal HoursBreak { get; set; }
        public int? CacheID { get; set; }
    }
}
