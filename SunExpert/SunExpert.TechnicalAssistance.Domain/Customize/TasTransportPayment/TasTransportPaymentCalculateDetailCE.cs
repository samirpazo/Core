using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPaymentCalculateDetailCE
    {
        public int? TrcID { get; set; }
        public int PymID { get; set; }
        public int? RcfID { get; set; }
        public string TrcMounth { get; set; }
        public int? TrcWeek { get; set; }
        public DateTime? TrcDateReception { get; set; }
        public string TypeCosteName { get; set; }
        public string TrcPlate { get; set; }
        public string ZonName { get; set; }
        public string TrcNumberHarvestGuide { get; set; }
        public string TrcNumberReferralGuide { get; set; }
        public int? TrcCapacityJabas { get; set; }
        public int? TrcJabasHarvested { get; set; }
        public int? TrcJabasHarvestedAditional { get; set; }
        public int? TrcRange { get; set; }
        public string TypeChargeName { get; set; }
        public int? TrcDistance { get; set; }
        public string TypeCultiveName { get; set; }


        //Centro de Costo
        public int? BslID { get; set; }
        public string BslName { get; set; }
        public string CceID { get; set; }
        public string CceName { get; set; }
        public string CsaAccount { get; set; }
        public string CsaAccountName { get; set; }
        public string CsaDescription { get; set; }
        public string TrcDescription { get; set; }
        public string TrcObservation { get; set; }




        public decimal? OddTaxPercentage { get; set; }
        public int? OddQuantity { get; set; }
        public decimal? OddTaxAmount { get; set; }
        public decimal? OddAmount { get; set; }
        public decimal? OddUnitPrice { get; set; }
        public string PrjCode { get; set; }
        public string TaxCode { get; set; }
        public byte? TypeCost { get; set; }


        public decimal? TrcPrice { get; set; }
        public decimal? TrcPriceAditional { get; set; }
        public decimal? TrcPriceTotal { get; set; }




        //public string TrcReasonSocial { get; set; }
        //public string TrcRuc { get; set; }
        //public int? ZonID { get; set; }
        //public byte? TypeCoste { get; set; }
        //public byte? TypeCharge { get; set; }
        //public byte TypeCultive { get; set; }
        //public string CsaAccountConcept { get; set; }
    }
}
