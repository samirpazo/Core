namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfScaffold
    {
        public int ScfId { get; set; }
        public string ScfCode { get; set; }
        public string ScfDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public byte ScfStatus { get; set; }
    }
}
