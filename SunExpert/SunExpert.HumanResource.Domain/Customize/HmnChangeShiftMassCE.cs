using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnChangeShiftMassCE
    {
        public int? AgtID { get; set; }
        public int? AreID { get; set; }
        public byte? TypeTurno { get; set; }
        public byte? TypeTurnoEdit { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string TypeAreaName { get; set; }
        public string TypeShiftName { get; set; }
        public DateTime? DateInitContrat { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? WkrID { get; set; }
        public int? SdwID { get; set; }
        public string TypeShiftNameShedule { get; set; }

    }
}
