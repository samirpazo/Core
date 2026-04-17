namespace SunExpert.Management.Domain
{
    public partial class MngWorkerMenuType
    {
        public int WkmID { get; set; }
        public int WkrID { get; set; }
        public int MntID { get; set; }
        public System.DateTime WkmValidityDate { get; set; }
        public string WkmReason { get; set; }
        public byte WkmStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
    }
}
