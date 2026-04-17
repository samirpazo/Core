using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region Transport Config Coste

        #region Transport Config Coste - Paginated
        DataTableAdapter TasTransportConfigCoste_P(DataTableRequest dt);
        #endregion

        #endregion
    }
}
