using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfCoolingChamber
    {

        public int CocID { get; set; }
        public int CocIDOLD { get; set; }
        public int PltID { get; set; }
        public int ChaID { get; set; }
        public byte CocStatus { get; set; }
        public DateTime? CocDateBegin { get; set; }
        public DateTime CocDateEnd { get; set; }
        public decimal? CocGrossWeight { get; set; }
        public byte TypeChamberTunnel { get; set; }
        public int? ChpID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public int? ChcID { get; set; }
        public int? ChrID { get; set; }
        public decimal? CodTempPulpe01 { get; set; }

    }
}
