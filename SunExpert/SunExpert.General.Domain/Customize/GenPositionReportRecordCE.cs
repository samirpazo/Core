using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPositionReportRecordCE
    {
        public int RrpID { get; set; }
        public int RppID { get; set; }
        public int Number { get; set; }
        public string RppDescription { get; set; }
        public int? PstID { get; set; }
        public string PstFrequency { get; set; }
        public string RppUsers { get; set; }
        public byte SecStatus { get; set; }
        public byte RppStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        public int HasObservation { get; set; }
        public string UsrName { get; set; }
        public DateTime? SecCreate { get; set; }
        public string Comment { get; set; }
        public int? Line { get; set; }
    }
}
