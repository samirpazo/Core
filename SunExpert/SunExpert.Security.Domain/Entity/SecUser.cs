namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecUser
    {
        public SecUser()
        {
            //   SecUserOption = new HashSet<SecUserOption>();
        }

        public int UsrID { get; set; }
        public int? AreID { get; set; }
        public string UsrName { get; set; }
        public string UsrPassword { get; set; }
        public byte UsrPasswordChange { get; set; }
        public int? NtpID { get; set; }
        public byte UsrStatus { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string SignatureBase64 { get; set; }


        //     public virtual ICollection<SecUserOption> SecUserOption { get; set; }

    }
}
