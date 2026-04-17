using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasWeeklyProjection
    {
        public int WptID { get; set; }
        public int FltID { get; set; }
        public int CmaID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int PrsSuperviceID { get; set; }
        public int PdsID { get; set; }
        public int WptYear { get; set; }
        public DateTime? WptDateBegin { get; set; }
        public DateTime? WptDateEnd { get; set; }
        public int WptProjectedJabas { get; set; }
        public byte? TypeWeeklyProjection { get; set; }
    }
}
