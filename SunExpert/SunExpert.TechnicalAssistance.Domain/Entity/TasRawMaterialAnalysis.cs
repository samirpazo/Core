using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasRawMaterialAnalysis
    {
        public int RmnID { get; set; }
        public int FltID { get; set; }
        public DateTime? RmnDateAnalysis { get; set; }
        public string RmnDocumentNumber { get; set; }
        public string RmnFilePath { get; set; }
        public byte RmnTypeAnalysis { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
