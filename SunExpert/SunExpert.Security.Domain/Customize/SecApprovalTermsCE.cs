namespace SunExpert.Security.Domain
{
    public class SecApprovalTermsCE
    {
        public int AtmID { get; set; }
        public int AccID { get; set; }
        public byte TypeTerms { get; set; }
        public byte TypeOperator { get; set; }
        public string AtmCondition { get; set; }
        public string AtmValue { get; set; }
        public byte SecStatus { get; set; }
        public string TypeTermsText { get; set; }
        public string TypeOperatorText { get; set; }
    }
}
