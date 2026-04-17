namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfReceptionFreshData
    {

        public int PrdID { get; set; }
        public int PrsID { get; set; }
        public string TypeSupplierName { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardName { get; set; }
        public byte TypeProducer { get; set; }
        public byte TypeSupplier { get; set; }
        public byte PrdStatus { get; set; }
        public byte PrdStatusSap { get; set; }
        public byte SecStatus { get; set; }

    }
}

