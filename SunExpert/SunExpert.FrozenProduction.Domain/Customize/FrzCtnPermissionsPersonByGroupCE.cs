using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnPermissionsPersonByGroupCE
    {
        public int PpgID { get; set; }
        public int? PdgID { get; set; }
        public int? PgdID { get; set; }
        public DateTime? PpgExitHour { get; set; }
        public byte? PpgMotive { get; set; }
        public DateTime? PpgEntryHour { get; set; }
        public string PdgNameGroup { get; set; }
        public string PgdPersonGroups { get; set; }
        public string TypePermissions { get; set; }
        public string DatePerson { get; set; }
        public string timePermissions { get; set; }
        public TimeSpan? entryHour { get; set; }
        public TimeSpan? exitHour { get; set; }
        public int? CttID { get; set; }
        public int? ClpID { get; set; }
        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? PrsID { get; set; }
        public string fullNamePerson { get; set; }
        public string PrsNumberDocument { get; set; }
        public DateTime? PpgDate { get; set; }
    }
}
