using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Color - Paginated
        DataTableAdapter PrfColor_P(DataTableRequest obj);
        #endregion

        #region Color - Save
        PrfBrixColorCultive PrfColor_Save(PrfBrixColorCultive obj);
        #endregion 
    }
}
