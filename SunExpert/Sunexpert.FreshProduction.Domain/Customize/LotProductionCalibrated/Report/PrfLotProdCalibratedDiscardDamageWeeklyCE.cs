namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedDiscardDamageWeeklyCE
    {
        public string WeekNumber { get; set; }
        public string ZonDescription { get; set; }
        public string Concatenates { get; set; }
        public int AmountJabasWeigh { get; set; }
        public decimal WbbNetWeight { get; set; }
        public decimal LdhDiscartTotal { get; set; }
        public decimal LdhDiscartTotalPerce { get; set; }
        public decimal LdhMatureDiscart { get; set; }
        public decimal LdhCaliber06 { get; set; }
        public decimal LdhOverweight { get; set; }
        public decimal LdhDamage { get; set; }
        public string DdcDescription { get; set; }
        public decimal PersentForDamage { get; set; }

    }
}
