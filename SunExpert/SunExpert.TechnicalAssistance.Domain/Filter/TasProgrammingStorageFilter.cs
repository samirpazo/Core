using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageFilter
    {

        public DateTime cDateInitial { get; set; }
        public DateTime cDateFin { get; set; }
        public int PseID { get; set; }

        public string TptEnrollment { get; set; }

        public int PseState { get; set; }
        public int UsrCreateID { get; set; }
    }
}
