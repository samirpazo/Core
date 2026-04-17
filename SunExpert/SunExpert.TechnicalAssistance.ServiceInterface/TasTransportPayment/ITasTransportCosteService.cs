using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region Transport Config Coste

        #region Transport Config Coste - Paginated
        DataTableAdapter TasTransportConfigCoste_P(DataTableRequest dt);
        #endregion

        #region Transport Config Coste - Grabar
        TasTransportCoste TasTransportConfigCoste_Save(TasTransportCoste obj);
        #endregion

        #endregion

    }
}
