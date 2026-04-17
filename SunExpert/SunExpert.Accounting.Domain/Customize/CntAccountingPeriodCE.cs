using System;
namespace SunExpert.Accounting.Domain.Customize
{
    public class CntAccountingPeriodCE
    {
        public int CprID { get; set; }
        public int? CprYear { get; set; }
        public int? CprMonth { get; set; }
        public DateTime CprBeginDate { get; set; }
        public DateTime CprEndDate { get; set; }
        public int? CprRecordsProcessed { get; set; }
        public DateTime? CprProcessDate { get; set; }
        public string CprNotes { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public string CprMonthName { get; set; }
    }
}
