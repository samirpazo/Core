using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnHistoryWorkerCE
    {
        public int VcdID { get; set; }
        public DateTime? VcdDateInit { get; set; }
        public DateTime? VcdDateEnd { get; set; }
        public string VctPeriod { get; set; }
        public int? VctDays { get; set; }
        public int? VcdDays { get; set; }
        public string NumBallot { get; set; }
        public string VctObservation { get; set; }
    }
}
