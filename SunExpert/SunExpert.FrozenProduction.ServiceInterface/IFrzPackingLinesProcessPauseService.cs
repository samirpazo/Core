using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Guardar
        FrzPackingLinesProcessPause FrzPackingLinesProcessPause_Save(FrzPackingLinesProcessPause obj);
        #endregion



        #region Listar el ulitmo estado de la linea
        List<FrzPackingLinesProcessPauseCE> FrzPackingLinesProcessPause_LastPauseByLine(FrzPackingLinesProcessPauseCE obj);
        #endregion


    }
}
