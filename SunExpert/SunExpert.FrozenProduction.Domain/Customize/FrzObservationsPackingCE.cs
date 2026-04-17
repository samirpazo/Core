using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzObservationsPackingCE
    {
        public int FopID { get; set; }
        public int? TypeGroup { get; set; }
        public int? TypeSubGroup { get; set; }

        public byte? FopStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypeObservation { get; set; }
        public string TypeSubGroupName { get; set; }
        public string TypeGroupName { get; set; }
        public string FopStatusColor { get; set; }
        public string FopStatusName { get; set; }
    }
}
