namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzStockMadurationCE
    {
        public decimal? CountCalifornian { get; set; }
        public decimal? CountChamber { get; set; }
        public decimal? CountAmbient { get; set; }
        public decimal? CountTunnel { get; set; }


        public decimal? AmountWeight { get; set; }
        public decimal? AmountWeightNet { get; set; }
        //public decimal? CapacityTon { get; set; }
        //public decimal? CapacityTonNet { get; set; }
        public string NameProcess { get; set; }
        public byte? TypeProcess { get; set; }
    }
}
