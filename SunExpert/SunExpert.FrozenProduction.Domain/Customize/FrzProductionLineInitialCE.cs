using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProductionLineInitialCE
    {
        public int? ClpID { get; set; }
        public DateTime? DateProcess { get; set; }
        public int? UsrCreateID { get; set; }

        public int? TrnID { get; set; }
        public int? TypeTurn { get; set; }
        public byte? TypeCultive { get; set; }
        public int? LncID { get; set; }
        public virtual List<FrzProductionLineCE> ProductionLines { get; set; }
    }
}
