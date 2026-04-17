namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProductionGroupDetail
    {
        public int PgdID { get; set; }
        public int PdgID { get; set; }
        public string PgdName { get; set; }
        public string PgdLastName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public int CtrID { get; set; }
        public int WkrID { get; set; }
        public int? PgdRol { get; set; }


        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual FrzProductionGroup FrzProductionGroup { get; set; }
    }
}
