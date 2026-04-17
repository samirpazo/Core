namespace SunExpert.HumanResource.Domain
{
    public partial class HmnCancelDocument
    {
        public int CcdID { get; set; }
        public byte TypeDocument { get; set; }
        public string CcdDocumentNumber { get; set; }
        public int CcdDocumentID { get; set; }
        public string CcdReason { get; set; }
        public int UsrID { get; set; }
        public byte TypeCancelation { get; set; }
        public System.DateTime CcdDate { get; set; }
        public byte SecStatus { get; set; }

        //public virtual SecUser SecUser { get; set; }
    }
}
