using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region Paginado de transbordos
        DataTableAdapter TasTransferTruck_P(DataTableRequest dt);
        #endregion
    }
}
