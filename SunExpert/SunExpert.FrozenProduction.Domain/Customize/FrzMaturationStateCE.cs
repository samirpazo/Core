namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationStateCE
    {

        public int MtsID { get; set; }
        public string MtsDescription { get; set; }
        public string MtsColor { get; set; }
        public decimal MtsValueConditional01 { get; set; }
        public decimal MtsValueConditional02 { get; set; }
        public decimal MtsValueConditional03 { get; set; }

        public string MtsColorConditional01 { get; set; }
        public string MtsColorConditional02 { get; set; }
        public string MtsColorConditional03 { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? TypeStateMD { get; set; }
        public string DedDescription { get; set; }


    }
}
