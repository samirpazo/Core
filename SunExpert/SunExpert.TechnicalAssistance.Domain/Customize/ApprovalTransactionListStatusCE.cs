using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class ApprovalTransactionListStatusCE
    {
        public int? AtsID { get; set; }
        public DateTime? AtsDateTransaction { get; set; }
        public string DocumentNumber { get; set; }
        public string UserPerson { get; set; }
        public string PstName { get; set; }
        public string AtsStatusName { get; set; }
        public string AtsObservation { get; set; }
        public byte? TypeLevel { get; set; }
        public byte? AtsStatus { get; set; }


    }
}
