namespace SunExpert.General.Domain
{

    public partial class GenNaturalPersonFingerprint
    {
        public int NtpID { get; set; }
        public byte TypeFinger { get; set; }
        public string NfpValue { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        //public virtual SecUser SecUser { get; set; }
    }
}
