namespace SunExpert.Management.Domain.Customize
{
    public class MngBusDriverCE
    {
        public int BdrID { get; set; }
        public int BscID { get; set; }
        public int PrsID { get; set; }
        public string BdrLicenseNumber { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PrsFullName { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }
    }
}
