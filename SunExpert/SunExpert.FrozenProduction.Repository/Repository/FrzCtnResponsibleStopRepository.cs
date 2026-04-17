using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCtnResponsibleStop_P(DataTableRequest dt)
        {
            return _DbContext.FrzCtnResponsibleStop_P(dt);
        }

        public List<FrzCtnResponsibleStopCE> FrzCtnResponsibleStop_L(FrzCtnResponsibleStopCE obj)
        {
            return _DbContext.FrzCtnResponsibleStop_L(obj);
        }

    }
}
