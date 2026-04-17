using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzAssemblyBigBox_P(DataTableRequest dr);

        FrzAssemblyBigBox FrzAssemblyBigBox_Save(FrzAssemblyBigBox fas);

        FrzAssemblyBigBoxCE getFrzAssemblyBigBox(FrzAssemblyBigBox fas);
    }
}
