using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region Paginado de transbordos
        DataTableAdapter TasTransferTruck_P(DataTableRequest dt);
        #endregion

        #region Guardar de transbordos
        TasTransferTruck TasTransferTruck_Save(TasTransferTruck obj);
        #endregion
    }
}
