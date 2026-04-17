using System;
using System.ComponentModel.DataAnnotations;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingGroupDetail
    {
        [Key]
        public int PgdID { get; set; }
        public int PggID { get; set; }
        public string PgdName { get; set; }
        public string PgdLastName { get; set; }
        public string PrsDocumentNumber { get; set; }

        public int? PrsID { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual FrzPackingGroup frzPackingGroup { get; set; }
    }
}
