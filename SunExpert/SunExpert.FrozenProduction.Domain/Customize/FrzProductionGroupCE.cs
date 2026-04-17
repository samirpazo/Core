using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProductionGroupCE
    {
        public int PdgID { get; set; }
        public string PdgNameGroup { get; set; }
        public int? PdgStatus { get; set; }
        public string sStatus { get; set; }
        public int? numberPerson { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual List<FrzProductionGroupDetail> FrzProductionGroupDetail { get; set; }
        public int? TypeTurn { get; set; }
        public string TypeTurnName { get; set; }

        //public string PgdName { get; set; }
    }
}
