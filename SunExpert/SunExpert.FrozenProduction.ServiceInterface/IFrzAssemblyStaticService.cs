using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzAssemblyStatic_P(DataTableRequest dr);

        FrzAssemblyStatic FrzAssemblyStatic_Save(FrzAssemblyStatic fas);

        FrzAssemblyStatic getFrzAssemblyStatic(FrzAssemblyStatic fas);

        List<FrzAssemblyStaticQrCE> FrzCtnAssemblyStatic_GetQr(FrzAssemblyStaticQrCE obj);
        FrzAssemblyStaticCE getCorrelative(FrzAssemblyStatic fas);

    }
}
