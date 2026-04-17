using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region TasInputOutputMaterialDetail
        void TasWarehouseEntranceDetail_Save(List<TasWarehouseEntranceDetail> obj);

        DataTableAdapter TasWarehouseEntranceDetail_P(DataTableRequest dt);
        #endregion


    }
}
