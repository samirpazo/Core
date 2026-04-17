using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Listar el ulitmo estado de la linea
        public FrzCtnLinesProcessStopCE FrzCtnLinesProcessStop_LastStopByLine(FrzCtnLinesProcessStopCE obj)
        {
            return _DbContext.FrzCtnLinesProcessStop_LastStopByLine(obj);
        }
        #endregion
    }
}
