using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnVacationsProgramingApprovedDetail
    {
        public int VcdDays { get; set; }
        public string VctPeriod { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string VcdObservation { get; set; }
        public DateTime VcdDateInit { get; set; }
        public DateTime VcdDateEnd { get; set; }
        public int UsrCreateID { get; set; }
    }
}
