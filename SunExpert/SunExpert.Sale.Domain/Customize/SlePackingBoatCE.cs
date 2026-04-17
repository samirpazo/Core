namespace SunExpert.Sale.Domain.Customize
{
    public class SlePackingBoatCE
    {
        public int SpwID { get; set; }
        public string Variety { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int VrtID { get; set; }
        public string VrtDescription { get; set; }
        public int ZonID { get; set; }
        public string ZonDescription { get; set; }
        public int TcID { get; set; }
        public string TcDescription { get; set; }
        public int SpwWeek { get; set; }
        public decimal? SdpMonday { get; set; }
        public decimal? SdpTuesday { get; set; }
        public decimal? SdpWednesday { get; set; }
        public decimal? SdpThursday { get; set; }
        public decimal? SdpFriday { get; set; }
        public decimal? SdpSaturday { get; set; }
        public decimal? SdpSunday { get; set; }
        public decimal? SpwTotal { get; set; }
        public decimal? SpwContainer { get; set; }
        public decimal? SpwPallet { get; set; }
    }
}
