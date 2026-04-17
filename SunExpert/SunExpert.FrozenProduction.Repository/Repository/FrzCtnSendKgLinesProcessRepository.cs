using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public int FrzCtnSendKgLinesProcess_Save(FrzCtnSendKgLinesProcessCE obj)
        {
            return _DbContext.FrzCtnSendKgLinesProcess_Save(obj);
        }

        public int FrzCtnSendKgLinesProcess_U(FrzCtnSendKgLinesProcessCE obj)
        {
            return _DbContext.FrzCtnSendKgLinesProcess_U(obj);
        }
        public List<FrzCtnSendKgLinesProcessCE> FrzCtnSendKgLinesProcess_List(FrzCtnSendKgLinesProcessCE obj)
        {
            return _DbContext.FrzCtnSendKgLinesProcess_List(obj);
        }
        public List<FrzCtnLinesProcessConfigHourCondRoleCE> FrzCtnLinesProcessConfigHourCondRole_List(FrzCtnLinesProcessConfigHourCondRoleCE obj)
        {
            return _DbContext.FrzCtnLinesProcessConfigHourCondRole_List(obj);
        }
    }
}
