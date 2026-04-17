namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfOrderRequestCalibratedDetailCE
    {
        public int OrdID { get; set; }
        public int? OrcID { get; set; }
        public int? TcID { get; set; }
        public string TcDescription { get; set; }
        //public byte TypeCertification { get; set; }
        //public byte TypeCertificationID { get; set; }
        //public string TypeCertificationName { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
