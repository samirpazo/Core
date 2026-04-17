using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProductionGroupDetailCE
    {
        public int PdgID { get; set; }
        public int PgdID { get; set; }
        public string PgdName { get; set; }
        public string PgdLastName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public int CtrID { get; set; }
        public int WkrID { get; set; }
        public string PgdPersonGroups { get; set; }
        public byte? TypeRoll { get; set; }
        public string LpmHourInitial { get; set; }


        public DateTime? DateProcess { get; set; }
        public int? TrnID { get; set; }
        public byte? TypeTurn { get; set; }
        public byte? TypeCultive { get; set; }
        public int? ClpID { get; set; }
        public int? PgdRol { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
