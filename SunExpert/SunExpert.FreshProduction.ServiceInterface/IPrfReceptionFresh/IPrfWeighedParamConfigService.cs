using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region PrfWeighedParamConfig - Paginated
        DataTableAdapter PrfWeighedParamConfig_P(DataTableRequest dt);
        #endregion

        #region PrfWeighedParamConfig - Save
        PrfWeighedParamConfig PrfWeighedParamConfig_I(PrfWeighedParamConfig obj);
        #endregion
    }
}
