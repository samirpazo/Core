namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzDollProccessDetail
    {

        public int DldID { get; set; }
        public int DlpID { get; set; }
        public int DldCorrelative { get; set; }
        public int DldQuantity { get; set; }
        public int RcfID { get; set; }
        public int VrtID { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCrop { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public int LlpID { get; set; }
        public int LpsID { get; set; }

    }
}
