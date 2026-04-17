using System;
using System.ComponentModel.DataAnnotations;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingGroupDetailCE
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
        public string LpmHourInitial { get; set; }
        public DateTime? HourInitial { get; set; }
        public int? PawID { get; set; }
        public int? TypeRoll { get; set; }
        public int? PalID { get; set; }
        public int? PaoID { get; set; }
    }
}
