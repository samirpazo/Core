using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnMarkingInsertCE
    {
        public int WkrID { get; set; }
        public DateTime MrkMarking { get; set; }
        public byte? MrkIncidence { get; set; }
        public string Ip { get; set; }
        public string MrkObservation { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
