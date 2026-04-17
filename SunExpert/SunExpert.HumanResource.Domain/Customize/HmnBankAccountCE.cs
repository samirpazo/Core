using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnBankAccountCE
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
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual HmnWorkertCE WorkertCE { get; set; }

        public string TypePayName { get; set; }
        public string TypeAccountName { get; set; }
        public string TypeMoneyName { get; set; }
        public string TypeEntityBankName { get; set; }
        public string BatIsDefaultName { get; set; }
        public string BatStatusName { get; set; }

    }
}
