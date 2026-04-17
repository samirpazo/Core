using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasRawMaterialAnalysisDetailCE
    {
        public int RmdID {  get; set; }
        public int RmnID {  get; set; }
        public byte RmdTypeSubstance { get; set; }
        public string RmdValue { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string RmdTypeSubstanceName { get; set; }
    }
}
