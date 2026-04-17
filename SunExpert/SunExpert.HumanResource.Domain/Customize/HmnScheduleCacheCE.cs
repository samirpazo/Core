using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnScheduleCacheCE
    {
        public int CacheID { get; set; }
        public int WkrID { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string WkrName { get; set; }
        public byte RangeDay { get; set; }
        public int AreID { get; set; }
        public string PrsDocumentNumber { get; set; }
        //public int VctID { get; set; }
        public int WacID { get; set; }
        public int HldID { get; set; }
        public string WkrAreaName { get; set; }
        //public string JobTitle { get; set; }
        //public DateTime ILAB_SddHourBegin { get; set; }
        //public DateTime ILAB_SddHourEnd { get; set; }
        public DateTime? HLAB_SddHourBegin { get; set; }
        public DateTime? HLAB_SddHourEnd { get; set; }
        public DateTime? HLAB_MrkBegin { get; set; }
        public DateTime? HLAB_MrkEnd { get; set; }
        public DateTime? HREF_SddHourBegin { get; set; }
        public DateTime? HREF_SddHourEnd { get; set; }
        public decimal HoursRequired { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal HoursBreak { get; set; }
        public decimal? HoursContingency { get; set; }
        public decimal HoursVacation { get; set; }
        public decimal HoursHoliday { get; set; }
        public decimal H_NETA { get; set; }
        public decimal HoursExtra { get; set; }
        public decimal HoursExtra25 { get; set; }
        public decimal HoursExtra35 { get; set; }
        public decimal HoursExtraDouble { get; set; }
        public decimal HoursExtraNight25 { get; set; }
        public decimal HoursExtraNight35 { get; set; }
        public decimal HoursExtraNightDouble { get; set; }
        public decimal HoursNight { get; set; }
        public Byte Compensate { get; set; }
        public Boolean DayPaid { get; set; }
        public Boolean IsRestDay { get; set; }
        public int SdwID { get; set; }
        public string StatusGeneral { get; set; }
        public string StatusDay { get; set; }
        public string AreName { get; set; }
        public string Details { get; set; }
    }
}
