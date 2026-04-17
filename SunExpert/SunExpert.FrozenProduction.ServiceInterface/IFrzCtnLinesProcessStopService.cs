using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region Guardar
        FrzCtnLinesProcessStop FrzCtnLinesProcessStop_Save(FrzCtnLinesProcessStop obj);
        #endregion

        #region Listar el ulitmo estado de la linea
        FrzCtnLinesProcessStopCE FrzCtnLinesProcessStop_LastStopByLine(FrzCtnLinesProcessStopCE obj);
        #endregion


    }
}
