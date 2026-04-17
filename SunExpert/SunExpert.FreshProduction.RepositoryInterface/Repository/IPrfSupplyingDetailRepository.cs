using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfSupplyingDetail_P(DataTableRequest dt);
        List<PrfSupplyingDetailCE> PrfSupplyingDetail_S(int LlpID, byte TypeDestiny);
    }
}
