using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnRecruitmentCall
    {
        public int NtpID { get; set;  }
        public int PrsID { get; set; }
        public string PpnNumberPhone { get; set; }         
        public string PrsDocumentNumber { get; set; }         
        public string NtpName { get; set; }         
        public string NtpPaternalSurname { get; set; }         
        public string NtpMaternalSurname { get; set; }         
        public string NtpFullName { get; set; }         
    }
}
