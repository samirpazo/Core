using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzObservationsPacking
    {
        public int FopID { get; set; }
        public int TypeGroup { get; set; }
        public int TypeSubGroup { get; set; }

        public byte FopStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public string TypeObservation { get; set; }

    }
}
