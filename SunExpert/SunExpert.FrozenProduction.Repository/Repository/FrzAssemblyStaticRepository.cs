using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzAssemblyStatic_P(DataTableRequest dt)
        {
            return _DbContext.FrzAssemblyStatic_P(dt);
        }

        public FrzAssemblyStatic getFrzAssemblyStatic(FrzAssemblyStatic fas)
        {
            return _DbContext.getFrzAssemblyStatic(fas);
        }

        public List<FrzAssemblyStaticQrCE> FrzCtnAssemblyStatic_GetQr(FrzAssemblyStaticQrCE obj)
        {
            return _DbContext.FrzCtnAssemblyStatic_GetQr(obj);
        }

        public FrzAssemblyStaticCE getCorrelative(FrzAssemblyStatic fas)
        {
            return _DbContext.getCorrelative(fas);
        }
    }
}
