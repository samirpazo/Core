using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region TasWarehouse
        TasWarehouse TasWarehouse_Save(TasWarehouse obj);

        DataTableAdapter TasWarehouse_P(DataTableRequest dt);
        #endregion


    }
}
