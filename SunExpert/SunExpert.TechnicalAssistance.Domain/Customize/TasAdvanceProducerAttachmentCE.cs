using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerAttachmentCE
    {

        public int ApaID { get; set; }
        public int AdpID { get; set; }
        public byte TypeAttachment { get; set; }
        public string TypeAttachmentName { get; set; } 
        public string FilePath { get; set; } 
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
