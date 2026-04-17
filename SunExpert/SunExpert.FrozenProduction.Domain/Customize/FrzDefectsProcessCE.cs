using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDefectsProcessCE
    {
        public int DfpID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCut { get; set; }
        public string DfpName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCutName { get; set; }
    }
}
