using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SlePreCampaignPayment_P(DataTableRequest dtr);

        SlePreCampaignPayment SlePreCampaignPayment_S(SlePreCampaignPayment obj);
    }
}
