using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfLotReceptionFreshCE
    {
        //AGREGADOS EN LA VERSION 2
        public int RcfGngID { get; set; }
        public DateTime? RcfDateReception { get; set; }
        public int? RcsGngID { get; set; }
        public int? RcfID { get; set; }
        public int? FrmID { get; set; }
        public int? SpvID { get; set; }
        public int? FrmQuantityHarvester { get; set; }
        public int? FrmQuantityEstimate { get; set; }
        public int? FrmQuantityReal { get; set; }
        public int? TotalJabas { get; set; }
        public int? PrdID { get; set; }
        public int? TypeAlert { get; set; }
        public int? FltID { get; set; }
        public int? NtpIDDriver { get; set; }
        public string DriverName { get; set; }
        public string VehPlate { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public decimal? WpbWeightNetTotal { get; set; }
        //

        //public int? LprID { get; set; }
        //public int? MarID { get; set; }
        //public int? AmountJabas { get; set; }
        //public int? TotalJabas { get; set; }
        //public string MarNumberReferralGuide { get; set; }
        //public int? FagID { get; set; }
        //public string FagName { get; set; }
        //public string TypeDestiny { get; set; }
        //public int? TypeCultive { get; set; }
        //public string ZonDescription { get; set; }
        //public float? WbbNetoWeightJabas { get; set; }
        ////public int PrdID { get; set; }
        //public int? ZonID { get; set; }
        //public string PrsDocumentNumber { get; set; }
        //public string PrdCardName { get; set; }
        //public string PrdCardCode { get; set; }
        //public DateTime? HvsDate { get; set; }
        //public DateTime? RcsDateReception { get; set; }

    }
}
