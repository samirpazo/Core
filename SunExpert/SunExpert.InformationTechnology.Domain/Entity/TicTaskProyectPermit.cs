using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicTaskProyectPermit
    {
        public int? TppID { get; set; }
        public int? TkpID { get; set; }
        public int? UsrID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
