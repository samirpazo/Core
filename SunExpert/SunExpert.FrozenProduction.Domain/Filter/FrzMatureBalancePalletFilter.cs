namespace SunExpert.FrozenProduction.Domain.Filter
{
    public class FrzMatureBalancePalletFilter
    {
        public string LlpIDString { get; set; }
        public int UsrCreateID { get; set; }
        public byte Destiny { get; set; }
        public int? LlpIDRepresentative { get; set; }
        public int? RcfIDRepresentative { get; set; }
        public int? PrsID { get; set; }
        public byte TypePallet { get; set; }
    }
}
