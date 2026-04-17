using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnContractListCE
    {
        public int AgcID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
        public DateTime NtpBirthDate { get; set; }
        public string PadAddress { get; set; }
        public string PadAddressReference { get; set; }
        public string DepName { get; set; }
        public string ProName { get; set; }
        public string DisName { get; set; }
        public string DisProDep { get; set; }
        public byte SecStatus { get; set; }
        public string Search { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? AmsStartDateMovement { get; set; }
        public DateTime? AmsEndDateMovement { get; set; }
        public string AreName { get; set; }
        public string PstNamevis { get; set; }

    }
}
