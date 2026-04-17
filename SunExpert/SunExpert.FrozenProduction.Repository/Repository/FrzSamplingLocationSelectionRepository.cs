using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        #region Paginado
        public DataTableAdapter FrzSamplingLocationSelection_P(DataTableRequest obj)
        {
            return _DbContext.FrzSamplingLocationSelection_P(obj);
        }
        #endregion


        #region Listar lugares de muestra selección
        public List<FrzSamplingLocationSelectionCE> FrzSamplingLocationSelection_L(FrzSamplingLocationSelectionCE obj)
        {
            return _DbContext.FrzSamplingLocationSelection_L(obj);
        }
        #endregion


    }
}
