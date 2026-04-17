namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberCustomerBrandDetail
    {
        public int CbdID { get; set; }
        public int CcbID { get; set; }
        //public int CumID { get; set; }
        public string CbdBrans { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual FrzChamberCustomerBrand FrzChamberCustomerBrand { get; set; }
    }
}
