using SunExpert.Helper.Plugin;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        DataTableAdapter SlePreCampaignPayment_P(DataTableRequest dtr);
    }
}
