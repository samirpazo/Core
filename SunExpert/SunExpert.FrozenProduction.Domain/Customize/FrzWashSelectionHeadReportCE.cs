using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzWashSelectionHeadReportCE
    {
        public string WssHourDate { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeSamplingLocationName { get; set; }


        public List<FrzWashSelectionCE> details { get; set; }
    }
}
