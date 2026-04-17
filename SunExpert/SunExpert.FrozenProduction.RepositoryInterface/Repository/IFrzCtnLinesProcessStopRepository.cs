using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        #region Listar el ulitmo estado de la linea
        FrzCtnLinesProcessStopCE FrzCtnLinesProcessStop_LastStopByLine(FrzCtnLinesProcessStopCE obj);
        #endregion
    }
}
