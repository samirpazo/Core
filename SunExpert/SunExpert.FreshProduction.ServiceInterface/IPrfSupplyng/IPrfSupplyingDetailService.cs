using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfSupplyingDetail_P(DataTableRequest dr);
        List<PrfSupplyingDetailCE> PrfSupplyingDetail_S(int LlpID, byte TypeDestiny);
    }
}
