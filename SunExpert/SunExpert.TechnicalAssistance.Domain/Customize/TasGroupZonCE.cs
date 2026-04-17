namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasGroupZonCE
    {

        public int GznID { get; set; }
        public int? ZonID { get; set; }
        public string ZonName { get; set; }
        public byte? TypeZon { get; set; }
        public string TypeZonName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? ZonDistance { get; set; }
    }
}
