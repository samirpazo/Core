using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        int FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcessCE obj);

        int FrzCtnSendKgLinesProcess_U(FrzCtnSendKgLinesProcessCE obj);
        List<FrzCtnSendKgLinesProcessCE> FrzCtnSendKgLinesProcess_List(FrzCtnSendKgLinesProcessCE obj);
        List<FrzCtnLinesProcessConfigHourCondRoleCE> FrzCtnLinesProcessConfigHourCondRole_List(FrzCtnLinesProcessConfigHourCondRoleCE obj);

    }
}
