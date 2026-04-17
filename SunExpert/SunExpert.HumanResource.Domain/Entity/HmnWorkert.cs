using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public class HmnWorkert
    {
        public int WkrID { get; set; }
        public int? WkrScireID { get; set; }
        public byte? WkrStatus { get; set; }
        public int? NtpID { get; set; }
        //public int? AgtID { get; set; }        
        public byte? Supervision { get; set; }
        public byte? Notification { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual ICollection<HmnHealth> Health { get; set; }
        public virtual ICollection<HmnPension> Pension { get; set; }
        public virtual ICollection<HmnBankAccount> BankAccount { get; set; }
        public virtual ICollection<HmnAgreement> Agreement { get; set; }
    }
}
