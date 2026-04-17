namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnLinesProcessCut
    {
        public int LpcID { get; set; }
        public int ClpID { get; set; }
        public int CttID { get; set; }
        public int LpcQuantityJaba { get; set; }        
        public string RcfIDS { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
