namespace SunExpert.HumanResource.Domain
{
    public class HmnBiometricWorkerCE
    {
        public int? BiwID { get; set; }
        public int? BieID { get; set; }
        public int? WkrID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? NtpID { get; set; }
        public string BiwPersonName { get; set; }
        public string BiwBiometricDisplay { get; set; }
        public byte? type { get; set; }
        public string PrsDocumentNumber { get; set; }
    }
}
