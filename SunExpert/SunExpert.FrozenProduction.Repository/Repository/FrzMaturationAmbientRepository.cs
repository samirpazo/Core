using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzMaturationAmbient_P(DataTableRequest obj)
        {
            return _DbContext.FrzMaturationAmbient_P(obj);
        }


        public List<FrzMaturationAmbientCE> FrzMaturationAmbient_L(FrzMaturationAmbientFilter obj)
        {
            return _DbContext.FrzMaturationAmbient_L(obj);
        }
    }
}
