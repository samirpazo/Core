using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingGroup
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
        public int TypeTurn { get; set; }
        public int TypeZoneWork { get; set; }

    }
}
