using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasTruckTransportCostCE
    {
        public int TtcID { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCoste { get; set; }
        public string TypeCosteName { get; set; }
        public byte? TypeKM { get; set; }
        public string TypeKMName { get; set; }
        public byte TypeModel { get; set; }
        public string TypeModelName { get; set; }
        public int? TtcCapacity { get; set; }
        public decimal TtcCost { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? ZonID { get; set; }
        public string ZonName { get; set; }
        public byte? TtcApplyRoute { get; set; }
        public byte? TtcApplyJabas { get; set; }
        public byte? TtcApplyAditional { get; set; }
        public decimal? TtcAditional { get; set; }

    }
}
