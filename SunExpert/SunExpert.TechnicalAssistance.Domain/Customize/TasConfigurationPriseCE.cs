using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasConfigurationPriseCE
    {

        public int CfpID { get; set; }
        public byte? TypePrice { get; set; }
        public decimal? CfpAmount { get; set; }
        public int? PrdID { get; set; }
        public byte? LocationID { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? CrtID { get; set; }
        public int? CtgID { get; set; }
        public int? ZneID { get; set; }
        public DateTime? CfpDateBegin { get; set; }
        public DateTime? CfpDateEnd { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeDestiny { get; set; }
        public byte? TypeCurrency { get; set; }
        public byte? CfpStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }


        public int? RcfID { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string ZneName { get; set; }
        public string TypeCurrencyName { get; set; }
        public string TypeDestinyName { get; set; }
        public string VrtName { get; set; }
        public string CfpStatusName { get; set; }

        public string CategoryCaliberText { get; set; }
        public string TypePriceText { get; set; }
        public string PrdCardName { get; set; }
        public string PrdCardCode { get; set; }
        public string LocationText { get; set; }
        public string TypeCertificationText { get; set; }

        public decimal? CfpAmountDiscard { get; set; }
        public decimal? CfpAmountBolillo { get; set; }
        public decimal? CfpAmountDevolution { get; set; }
        public byte? ExistSap { get; set; }


        public int? TcpID { get; set; }  //Leyner

    }
}
