using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzAssemblyBigBox_P(DataTableRequest dt);
        FrzAssemblyBigBoxCE getFrzAssemblyBigBox(FrzAssemblyBigBox fas);

        List<FrzAssemblyStaticQrCE> FrzCtnAssemblyStatic_GetQr(FrzAssemblyStaticQrCE obj);
    }
}
