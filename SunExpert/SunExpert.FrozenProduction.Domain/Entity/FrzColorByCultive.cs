namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzColorByCultive
    {
        public int CbcID { get; set; }
        public byte TypeCultive { get; set; }
        public string CbcName { get; set; }
        public string CbcColor { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public decimal? CbcValue { get; set; }
    }
}
