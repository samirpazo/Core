namespace SunExpert.Management.Domain.Entity
{
    public class MngBusDriver
    {
        public int BdrID { get; set; }
        public int BscID { get; set; }
        public int PrsID { get; set; }
        public string BdrLicenseNumber { get; set; }
        public int UsrCreateID { get; set; }
        public byte? SecStatus { get; set; } = (byte)1 ;
    }

    public class BusDriverMove
    {
        public int BdrID { get; set; }
        public int TargetBscID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
