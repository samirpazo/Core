using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzDefectsProcess_P(DataTableRequest dt);
        FrzDefectsProcess FrzDefectsProcess_S(FrzDefectsProcess obj);
        List<FrzDefectsProcessCE> FrzDefectsProcess_L(FrzDefectsProcessCE obj);
    }
}
