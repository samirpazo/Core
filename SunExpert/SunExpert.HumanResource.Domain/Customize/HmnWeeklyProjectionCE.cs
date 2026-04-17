using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnWeeklyProjectionCE
    {
        public int WprID { get; set; }
        // TODO: Agregar propiedades
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}