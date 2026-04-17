using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        #region Listar el ulitmo estado de la linea
        List<FrzPackingLinesProcessPauseCE> FrzPackingLinesProcessPause_LastPauseByLine(FrzPackingLinesProcessPauseCE obj);
        #endregion
    }
}
