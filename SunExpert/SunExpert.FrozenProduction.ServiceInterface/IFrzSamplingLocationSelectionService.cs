using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region Guardar
        FrzSamplingLocationSelection FrzSamplingLocationSelection_Save(FrzSamplingLocationSelection obj);
        #endregion

        #region Paginado
        DataTableAdapter FrzSamplingLocationSelection_P(DataTableRequest dr);
        #endregion

        #region Listar
        List<FrzSamplingLocationSelectionCE> FrzSamplingLocationSelection_L(FrzSamplingLocationSelectionCE obj);
        #endregion

    }
}
