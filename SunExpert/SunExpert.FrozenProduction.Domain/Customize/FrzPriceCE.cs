namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPriceCE
    {
        public decimal? SpecialPrice { get; set; }
        public decimal? CertificatePrice { get; set; }
        public decimal? StandarPrice { get; set; }
        public decimal? GeneralPrice { get; set; }
        public byte? TypeCurrency { get; set; }
        public string TypeCurrencyName { get; set; }
        public decimal? PriceInitial { get; set; }
        public string Currency { get; set; }
        public decimal? CfpAmount { get; set; }
        public int? CtgID { get; set; }
        public decimal? CfpAmountDiscard { get; set; }
        public decimal? CfpAmountBolillo { get; set; }
        public decimal? CfpAmountDevolution { get; set; }
    }
}
