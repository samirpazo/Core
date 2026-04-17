using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDisinfectedSelectionHeadReportCE
    {
        public string DssHourDate { get; set; }
        public string TypeCultiveName { get; set; }


        public List<FrzDisinfectedSelectionCE> details { get; set; }
    }
}
