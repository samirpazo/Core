using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnContractListDataCE
    {
        public int AgcID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte? TypeLaborDocument { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }
    }
}
