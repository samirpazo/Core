namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportPriceFilter
    {
        //public int cCultiveFilter { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCoste { get; set; }
        public int ZonID { get; set; }
        public bool Execute { get; set; }
        public int TrpID { get; set; }
    }
}
