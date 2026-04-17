using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region Company - Datos de la empresa
        PrfCompanyCE PrfCompany_GetCompany();
        #endregion

    }
}
