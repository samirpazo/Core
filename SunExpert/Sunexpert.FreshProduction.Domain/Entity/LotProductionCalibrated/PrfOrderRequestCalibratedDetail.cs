namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfOrderRequestCalibratedDetail
    {
        public int OrdID { get; set; }
        public int OrcID { get; set; }
        public int TcID { get; set; }
        //public int TypeCertificationID { get; set; }
        //public byte TypeCertification { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public PrfOrderRequestCalibrated PrfOrderRequestCalibrated { get; set; }
    }
}
