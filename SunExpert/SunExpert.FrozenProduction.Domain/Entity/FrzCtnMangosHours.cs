namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnMangosHours
    {
        public int CmhID { get; set; }
        public int ClpID { get; set; }
        public int CttID { get; set; }
        public int TrnID { get; set; }
        public byte TypeCultive { get; set; }
        public int PdgID { get; set; }
        public int CmhNumbersMango { get; set; }
        public int CmhJabaMango { get; set; }
        public int CmhState { get; set; }

        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
