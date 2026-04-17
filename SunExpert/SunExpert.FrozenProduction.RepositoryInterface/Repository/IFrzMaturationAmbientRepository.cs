using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        DataTableAdapter FrzMaturationAmbient_P(DataTableRequest dt);

        List<FrzMaturationAmbientCE> FrzMaturationAmbient_L(FrzMaturationAmbientFilter obj);

    }
}
