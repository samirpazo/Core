using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzDefectsProcess_P(DataTableRequest dt)
        {
            return _DbContext.FrzDefectsProcess_P(dt);
        }
        public List<FrzDefectsProcessCE> FrzDefectsProcess_L(FrzDefectsProcessCE obj)
        {
            return _DbContext.FrzDefectsProcess_L(obj);
        }
    }
}
