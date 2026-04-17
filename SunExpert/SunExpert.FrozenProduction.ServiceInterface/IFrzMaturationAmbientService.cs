using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzMaturationAmbient FrzMaturationAmbient_Save(FrzMaturationAmbient obj);

        DataTableAdapter FrzMaturationAmbient_P(DataTableRequest dr);

        List<FrzMaturationAmbientCE> FrzMaturationAmbient_L(FrzMaturationAmbientFilter obj);
    }
}
