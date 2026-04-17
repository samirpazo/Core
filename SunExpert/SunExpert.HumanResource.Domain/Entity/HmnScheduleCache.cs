using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnScheduleCache
    {
        public int CacheID { get; set; }
        public int WkrID { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string WkrName { get; set; }
        public Byte RangeDay { get; set; }
        public int AreID { get; set; }
        public int VctID { get; set; }
        public int WacID { get; set; }
        public int HldID { get; set; }
        public string WkrAreaName { get; set; }
        //public string JobTitle { get; set; }
        //public DateTime ILAB_SddHourBegin { get; set; }
        //public DateTime ILAB_SddHourEnd { get; set; }
        public DateTime HLAB_SddHourBegin { get; set; }
        public DateTime HLAB_SddHourEnd { get; set; }
        //public DateTime HREF_SddHourBegin { get; set; }
        //public DateTime HREF_SddHourEnd { get; set; }
        public decimal HoursRequired { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal HoursBreak { get; set; }
        public decimal HoursContingency { get; set; }
        public decimal HoursVacation { get; set; }
        public Byte Compensate { get; set; }
        public Byte DayPaid { get; set; }
    }
}
