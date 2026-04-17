using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Listar el ulitmo estado de la linea
        public List<FrzPackingLinesProcessPauseCE> FrzPackingLinesProcessPause_LastPauseByLine(FrzPackingLinesProcessPauseCE obj)
        {
            return _DbContext.FrzPackingLinesProcessPause_LastPauseByLine(obj);
        }
        #endregion
    }
}
