using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfLotProductionFilterCE
    {
        public int LprID { get; set; }
        public int? Dato { get; set; }
        public int? LprTotalJava { get; set; }
        public string PrdCardName { get; set; }
        public int? FltID { get; set; }
        public int? LprAlert { get; set; }
        public string FltName { get; set; }
        public string LotCode { get; set; }
        public string DedDescription { get; set; }
        public string VrtDescription { get; set; }
        public decimal? LprGrossWeight { get; set; }
        public decimal? LprNetWeight { get; set; }
        public string Lote { get; set; }
        public string TcDescription { get; set; }
        public string MarNumberReferralGuide { get; set; }
        public string MarNumberHarvestGuide { get; set; }
        public int? HvsID { get; set; }
        public int? Indicador { get; set; }
        public int? TcID { get; set; }
        public int? LprStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //edgar ultimos cambios

        public int? RcfID { get; set; }
        public string LotProduction { get; set; }
        public decimal? WbbNetWeight { get; set; }
    }
}
