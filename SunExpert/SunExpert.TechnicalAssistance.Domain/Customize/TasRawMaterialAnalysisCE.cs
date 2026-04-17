using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasRawMaterialAnalysisCE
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
        public string FltName { get; set; }
        public string FagName { get; set; }
        public string PrdCardName { get; set; }
        public string RmnTypeAnalysisName { get; set; }
        public string RmnTypeAnalysisGroup { get; set; }
        public string RmnFilePathName { get; set; }
    }
}
