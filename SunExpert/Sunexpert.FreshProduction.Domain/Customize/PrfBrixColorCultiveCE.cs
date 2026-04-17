namespace Sunexpert.FreshProduction.Domain
{
    public class PrfBrixColorCultiveCE
    {
        public int BxcID { get; set; }

        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public string BxcColorHexadecimal { get; set; }
        public string BxcColorDescription { get; set; }
        public byte? BxcStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
