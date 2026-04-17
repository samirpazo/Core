namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPalletLossesDetailCE
    {
        //public int? PapID { get; set; } 
        public int? PacID { get; set; }
        public int? NumberBoxesLosses { get; set; }
        public decimal? WeightNetBoxesLosses { get; set; }
        public string Observations { get; set; }
        public FrzChamberPalletLossesCE armedPallet { get; set; }
    }
}
