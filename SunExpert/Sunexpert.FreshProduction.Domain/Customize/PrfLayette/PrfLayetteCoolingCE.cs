using System;

namespace Sunexpert.FreshProduction.Domain.Customize.PrfLayette
{
    public class PrfLayetteCoolingCE
    {

        public int LytID { get; set; }
        public int? LytRow { get; set; }
        public int? LytColumn { get; set; }
        public int? CoolingTime { get; set; }
        public byte? TypeCoolingStatus { get; set; }
        public string TypeCoolingStatusIcon { get; set; }
        public string TypeCoolingStatusColor { get; set; }
        public DateTime? LytDateEnd { get; set; }
        public DateTime? LytDateBegin { get; set; }

        public DateTime? DateEndCooling { get; set; }

        public int? TnkNumberTreatment { get; set; }
    }
}
