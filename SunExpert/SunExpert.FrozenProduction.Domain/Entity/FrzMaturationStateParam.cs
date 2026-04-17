namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzMaturationStateParam
    {
        public int MspID { get; set; }
        public int MtsID { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public decimal? MspTemperatureMin { get; set; }
        public decimal? MspTemperatureMax { get; set; }
        public decimal? MspTemperature { get; set; }
        public decimal? MspHourEthyleneMin { get; set; }
        public decimal? MspHourEthyleneMax { get; set; }
        public decimal? MspHourEthylene { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
