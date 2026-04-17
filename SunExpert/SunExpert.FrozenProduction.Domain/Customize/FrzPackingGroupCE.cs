using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingGroupCE
    {
        [Key]
        public int PggID { get; set; }
        public string PggNameGroup { get; set; }
        public int PggStatus { get; set; }

        // Variables predeterminadas
        public int SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime? SecCreate { get; set; }

        public DateTime? SecUpdate { get; set; }
        public virtual List<FrzPackingGroupDetail> frzPackingGroupDetailList { get; set; }

        public int? numberPerson { get; set; }
        public int? TypeTurn { get; set; }
        public string TypeTurnName { get; set; }
        public string TypeZoneWorkName { get; set; }
        public int? TypeZoneWork { get; set; }

    }
}
