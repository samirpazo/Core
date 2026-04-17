using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        DataTableAdapter TasParamTypeMaterial_P(DataTableRequest dt);
        TasParamTypeMaterial TasParamTypeMaterial_S (TasParamTypeMaterial obj);
        List<TasParamTypeMaterialCE> TasParamTypeMaterial_L(TasParamTypeMaterialFilter obj);
    }
}
