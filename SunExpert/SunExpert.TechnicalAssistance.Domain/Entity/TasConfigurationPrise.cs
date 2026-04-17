using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasConfigurationPrise
    {
        public int CfpID { get; set; }
        public byte TypePrice { get; set; }
        public decimal CfpAmount { get; set; }
        public int PrdID { get; set; }
        public int? CrtID { get; set; }
        public int? CtgID { get; set; }
        public int ZneID { get; set; }
        public DateTime CfpDateBegin { get; set; }
        public DateTime CfpDateEnd { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public byte TypeDestiny { get; set; }
        public byte TypeCurrency { get; set; }
        public byte CfpStatus { get; set; }
        public int? RcfID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? SecUpdate { get; set; }
        public byte? TypeNegociation { get; set; }


        public decimal CfpAmountDiscard { get; set; }
        public decimal CfpAmountBolillo { get; set; }
        public decimal CfpAmountDevolution { get; set; }

    }
}
