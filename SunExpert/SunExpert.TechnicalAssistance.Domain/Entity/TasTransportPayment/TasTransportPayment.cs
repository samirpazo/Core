using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPayment
    {

        public int? PymID { get; set; }
        public int? PymJabasHarvested { get; set; }
        public decimal PymPrice { get; set; }
        public decimal PymPriceAditional { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public int PymHigherDistance { get; set; }

        public decimal? OrdSubTotal { get; set; }
        public decimal? OrdTaxAmount { get; set; }
        public decimal? OrdTotal { get; set; }
        public int? OrdID { get; set; }
        //public string CardName { get; set; }
        //public int? CmpID { get; set; }
        //public int? ClassOperationPurchase { get; set; }
        //public int? ConID { get; set; }
        //public byte? OfficePurchase { get; set; }
        public string OrdAttach1 { get; set; }
        public string OrdAttach2 { get; set; }
        public string OrdAttach3 { get; set; }
        public string OrdAttach4 { get; set; }
        //public DateTime? OrdDate { get; set; }
        //public string SupCode { get; set; }
        //public byte? TypeCurrency { get; set; }

        public virtual List<TasTransportPaymentDetail> Detail { get; set; }
    }
}
