using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProductionGroup
    {
        public int PdgID { get; set; }
        public string PdgNameGroup { get; set; }
        public int PdgStatus { get; set; }

        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public int TypeTurn { get; set; }

        public virtual List<FrzProductionGroupDetail> FrzProductionGroupDetail { get; set; }
    }
}
