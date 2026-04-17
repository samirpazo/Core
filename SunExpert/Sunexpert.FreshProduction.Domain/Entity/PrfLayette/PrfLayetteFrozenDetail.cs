namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayetteFrozenDetail
    {
        public int FrdID { get; set; }
        public int FrzID { get; set; }
        public int LytID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual PrfLayetteFrozen PrfLayetteFrozen { get; set; }
    }
}
