namespace Sunexpert.FreshProduction.Domain
{
    public class PrfWeighedParamConfig
    {
        public int WpcID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCharge { get; set; }
        public decimal? WpcMin { get; set; }
        public decimal? WpcMax { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
