namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLinesGroup
    {
        public int PlgID { get; set; }
        public int PlpID { get; set; }
        public string PlgName { get; set; }
        public string PlgLastName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public int CtrID { get; set; }
        public byte PlgStatus { get; set; }





        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }





    }
}
