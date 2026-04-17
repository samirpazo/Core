using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain
{
    public class HmnAgreementPagCE
    {
        public int AgtID { get; set; }
        public int WkrID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
        public string NtpSurnames { get; set; }
        public string NtpName { get; set; }
        public DateTime? NtpBirthDate { get; set; }
        public byte? AgtStatus { get; set; }
        public DateTime? AgtBeginDate { get; set; }
        public DateTime? AgtEndDate { get; set; }
        public string AreName { get; set; }
        public int? AreID { get; set; }
        public string PstName { get; set; }
        public byte? TypePosition { get; set; }
        public byte? TypePayroll { get; set; }
        public int PrsID { get; set; }
        public string AgtSalary { get; set; }
        public int? WkrAdmonition { get; set; }
        public string PstIsBascCriticName { get; set; }
        public string PstIsBascCriticSSTName { get; set; }
        public byte? PstIsBascCritic { get; set; } // Criticidad de Basc
        public byte? PstIsBascCriticSST { get; set; } // Criticidad de BascSST
        public int? RecordTotal { get; set; } // Total
        public int? PstID { get; set; }

    }
}
