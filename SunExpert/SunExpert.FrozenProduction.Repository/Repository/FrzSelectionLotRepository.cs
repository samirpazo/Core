using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzSelectionLot_P(DataTableRequest dt)
        {
            return _DbContext.FrzSelectionLot_P(dt);
        }


        #region Company - Datos de la empresa
        public PrfCompanyCE PrfCompany_GetCompany()
        {
            return _DbContext.PrfCompany_GetCompany();
        }
        #endregion

    }
}
