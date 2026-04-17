using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzSubGroup_P(DataTableRequest obj)
        {
            return _DbContext.FrzSubGroup_P(obj);
        }
        public List<FrzSubGroupCE> FrzSubGroup_List(FrzSubGroup dr)
        {
            return _DbContext.FrzSubGroup_List(dr);
        }
    }
}
