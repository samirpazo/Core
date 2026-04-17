using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnMassiveAssistanceGangWithMarkingsCE : HmnMassiveAssistanceGangCE
    {
        // Propiedades adicionales para las marcaciones
        public int? MrkID { get; set; }
        public DateTime? MrkMarking { get; set; }
        public string MrkIncidence { get; set; }
        public string MrkObservation { get; set; }
        public string StatusMarkingName { get; set; }
        public byte? MrkSecStatus { get; set; }
    }
}
