namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingOrderFabricationDetailCE
    {
        public string mIssueMethod { get; set; }
        public string mItemCode { get; set; }
        public string mItemName { get; set; }
        public string mInventoryUOM { get; set; }
        public double mBaseQty { get; set; }
        public double mPlannedQty { get; set; }
        public int mOriginNum { get; set; }
        public string mCardCode { get; set; }
        public string mWarehouse { get; set; }
    }
}
