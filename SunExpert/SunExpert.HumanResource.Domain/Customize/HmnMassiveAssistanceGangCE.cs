using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnMassiveAssistanceGangCE
    {
        public int AgtID { get; set; }
        public int? AreID { get; set; }
        public int? NtpID { get; set; }
        public int? PrsID { get; set; }
        public int? WkrID { get; set; }
        public string AreName { get; set; }
        public string GngName { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public DateTime? AgtBeginDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

        public int? GngID { get; set; }
        public string Search {  get; set; }
        public DateTime? BeginDate { get; set; }
        public int? Everybody {  get; set; }
        public List<HmnMarkingCE> Markings { get; set; } = new List<HmnMarkingCE>();
    }
}
