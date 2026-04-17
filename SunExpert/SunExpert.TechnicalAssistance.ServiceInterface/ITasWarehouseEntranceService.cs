using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region TasWarehouseEntrance
        TasWarehouseEntrance TasWarehouseEntrance_Save(TasWarehouseEntrance obj);

        DataTableAdapter TasWarehouseEntrance_P(DataTableRequest dt);
        #endregion


    }
}
