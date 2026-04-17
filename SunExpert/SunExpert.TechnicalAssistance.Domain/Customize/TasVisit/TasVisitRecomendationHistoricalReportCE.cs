using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitRecomendationHistoricalReportCE
    {

        public DateTime? VstDate { get; set; }
        public string RchNote { get; set; }
        public string TypeApplicationName { get; set; }
        public string PlagueName { get; set; }
        public string Supplie { get; set; }
        public decimal RcmDose { get; set; }

    }
}
