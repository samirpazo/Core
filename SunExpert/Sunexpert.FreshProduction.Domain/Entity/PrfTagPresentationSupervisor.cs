using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfTagPresentationSupervisor
    {
        public int TpsID { get; set; }
        public int TrpID { get; set; }
        public int TpsAmount { get; set; }
        public int TpsDiscount { get; set; }
        public int RcfID { get; set; }
        public int LppID { get; set; }
        public int TpsAmountPrint { get; set; }
        public decimal TpsPrintWeight { get; set; }
        public decimal TpsWeightDiscount { get; set; }
        public byte TypeBoxPresentation { get; set; }
        public string TpsImageName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
