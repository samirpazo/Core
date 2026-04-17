using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasInputOutputMaterial
        TasInputOutputMaterial TasInputOutputMaterial_Save(TasInputOutputMaterial obj);

        DataTableAdapter TasInputOutputMaterial_P(DataTableRequest dt);
        #endregion
    }
}
