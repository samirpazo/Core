using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnContractListDataDetail
    {
        public int AcdID { get; set; }
        public int AgcID { get; set; }
        public int AmsID { get; set; }
        public int AgtID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual HmnContractListData certificate { get; set; }
    }
}
