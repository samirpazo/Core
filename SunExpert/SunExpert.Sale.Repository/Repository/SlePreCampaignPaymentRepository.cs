using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {

        public DataTableAdapter SlePreCampaignPayment_P(DataTableRequest dtr)
        {
            return _DbContext.SlePreCampaignPayment_P(dtr);
        }
    }
}
