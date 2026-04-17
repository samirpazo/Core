using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzDefectsProcess_P(DataTableRequest dt);
        List<FrzDefectsProcessCE> FrzDefectsProcess_L(FrzDefectsProcessCE obj);

    }
}
