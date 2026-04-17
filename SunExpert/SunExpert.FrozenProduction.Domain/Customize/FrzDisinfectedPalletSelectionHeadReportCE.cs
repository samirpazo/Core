using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzDisinfectedPalletSelectionHeadReportCE
    {
        public string DssHourDate { get; set; }
        public string TypeCultiveName { get; set; }
        public string SlsName { get; set; }


        public List<FrzDisinfectedPalletCE> details { get; set; }
    }
}
