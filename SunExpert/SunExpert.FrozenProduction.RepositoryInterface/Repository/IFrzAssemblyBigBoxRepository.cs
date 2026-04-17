using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzAssemblyStatic_P(DataTableRequest dt);
        FrzAssemblyStatic getFrzAssemblyStatic(FrzAssemblyStatic fas);
        FrzAssemblyStaticCE getCorrelative(FrzAssemblyStatic fas);
    }
}
