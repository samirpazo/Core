using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzAssemblyBigBox_P(DataTableRequest dt)
        {
            return _DbContext.FrzAssemblyBigBox_P(dt);
        }

        public FrzAssemblyBigBoxCE getFrzAssemblyBigBox(FrzAssemblyBigBox fas)
        {
            return _DbContext.getFrzAssemblyBigBox(fas);
        }
    }
}
