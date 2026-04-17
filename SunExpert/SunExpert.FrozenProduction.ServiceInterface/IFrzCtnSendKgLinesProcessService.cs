using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        //FrzCtnSendKgLinesProcess FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcess obj);
        int FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcessCE obj);

        int FrzCtnSendKgLinesProcess_U(FrzCtnSendKgLinesProcessCE obj);

        List<FrzCtnSendKgLinesProcessCE> FrzCtnSendKgLinesProcess_List(FrzCtnSendKgLinesProcessCE obj);
        List<FrzCtnLinesProcessConfigHourCondRoleCE> FrzCtnLinesProcessConfigHourCondRole_List(FrzCtnLinesProcessConfigHourCondRoleCE obj);
        void FrzCtnLinesProcessConfigHourCondRole_Save(FrzCtnLinesProcessConfigHourCondRole obj);
    }
}
