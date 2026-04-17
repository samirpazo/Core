namespace Sunexpert.FreshProduction.Domain
{
    public class PrfWeighedParamConfigCE
    {

        public int WpcID { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCharge { get; set; }
        public string TypeChargeName { get; set; }
        public decimal? WpcMin { get; set; }
        public decimal? WpcMax { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
