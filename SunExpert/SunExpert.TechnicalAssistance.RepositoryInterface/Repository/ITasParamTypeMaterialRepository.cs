using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        DataTableAdapter TasParamTypeMaterial_P(DataTableRequest dt);
        List<TasParamTypeMaterialCE> TasParamTypeMaterial_L(TasParamTypeMaterialFilter obj);
    }
}
