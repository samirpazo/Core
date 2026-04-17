using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public class HmnWorkertCE
    {
        public int WkrID { get; set; }
        public int? WkrScireID { get; set; }
        public byte? WkrStatus { get; set; }
        public int NtpID { get; set; }
        //public int? CtrID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? Supervision { get; set; }
        public byte? Notification { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string PrsDocumentNumber { get; set; }

        public List<HmnHealthCE> HealthCE { get; set; }
        public List<HmnPensionCE> PensionCE { get; set; }
        public List<HmnBankAccountCE> BankAccountsCE { get; set; }
        public HmnAgreementCE AgreementCE { get; set; }


    }
}
