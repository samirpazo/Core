namespace SunExpert.General.Domain
{
    public partial class GenLevelApprovalCE
    {
        public int LvaID { get; set; }
        public byte TypeApprovalCircuit { get; set; }
        public string TypeApprovalCircuitText { get; set; }
        public byte LvaOrder { get; set; }
        public string LvaName { get; set; }
        public byte SecStatus { get; set; }

    }
}
