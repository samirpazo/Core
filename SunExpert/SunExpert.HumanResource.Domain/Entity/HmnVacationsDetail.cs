using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnVacationsDetail
    {
        public int VcdID { get; set; }
        public int VctID { get; set; }
        public byte? PstBoss { get; set; }
        public DateTime? VcdDateInit { get; set; }
        public DateTime? VcdDateEnd { get; set; }
        public string VcdObservation { get; set; }
        //public int? VcdDays { get; set; }
        public byte? VcdStatus { get; set; }
        public byte? VcdCheck { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
