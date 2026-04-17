using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public class HmnContractListData
    {
        public int AgcID { get; set; }
        public int NtpID { get; set; }
        public int PrsID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte TypeLaborDocument { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<HmnContractListDataDetail> Detail { get; set; }
    }
}
