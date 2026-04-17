using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnPermissionsPersonByGroup
    {
        public int PpgID { get; set; }
        public int PdgID { get; set; }
        public int PgdID { get; set; }
        public DateTime PpgExitHour { get; set; }
        public byte PpgMotive { get; set; }
        public DateTime? PpgEntryHour { get; set; }
        public int? CttID { get; set; }
        public int? ClpID { get; set; }

        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public int PrsID { get; set; }
    }
}
