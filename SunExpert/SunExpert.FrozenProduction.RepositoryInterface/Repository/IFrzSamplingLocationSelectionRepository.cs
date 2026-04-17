using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        #region Paginado
        DataTableAdapter FrzSamplingLocationSelection_P(DataTableRequest dt);
        #endregion

        #region Listar los lugares de muestra selección
        List<FrzSamplingLocationSelectionCE> FrzSamplingLocationSelection_L(FrzSamplingLocationSelectionCE obj);
        #endregion


    }
}
