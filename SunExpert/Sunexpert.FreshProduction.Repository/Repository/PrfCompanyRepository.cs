using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Company - Datos de la empresa
        public PrfCompanyCE PrfCompany_GetCompany()
        {
            return _DbContext.PrfCompany_GetCompany();
        }
        #endregion


    }
}
