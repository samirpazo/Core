using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasInputOutputMaterialDetail
        void TasInputOutputMaterialDetail_Save(List<TasInputOutputMaterialDetail> obj);

        DataTableAdapter TasInputOutputMaterialDetail_P(DataTableRequest dt);
        #endregion
    }
}
