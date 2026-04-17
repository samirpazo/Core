using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasParamTypeMaterial_P(DataTableRequest dt)
        {
            return _DbContext.TasParamTypeMaterial_P(dt);
        }

        public List<TasParamTypeMaterialCE> TasParamTypeMaterial_L(TasParamTypeMaterialFilter fl)
        {
            return _DbContext.TasParamTypeMaterial_L(fl);
        }
    }
}