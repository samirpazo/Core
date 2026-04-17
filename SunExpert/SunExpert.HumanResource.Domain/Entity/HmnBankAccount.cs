namespace SunExpert.HumanResource.Domain
{
    public class HmnBankAccount
    {
        public int BatID { get; set; }
        public string BatAccountNumber { get; set; }
        public int WkrID { get; set; }
        public byte? TypeAccount { get; set; }
        public byte? TypeEntityBank { get; set; }
        public byte? TypeMoney { get; set; }
        public byte? TypePay { get; set; }
        public string BatCCI { get; set; }
        public byte? BatIsDefault { get; set; }
        public byte? BatStatus { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnWorkert HmnWorkert { get; set; }
    }
}
