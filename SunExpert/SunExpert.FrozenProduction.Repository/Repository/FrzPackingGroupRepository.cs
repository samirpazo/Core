using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingGroup_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingGroup_P(dt);
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroupDetail_L(FrzPackingGroup obj)
        {
            return _DbContext.FrzPackingGroupDetail_L(obj);
        }

        public List<FrzPackingGroup> FrzPackingGroup_L(FrzPackingGroup obj)
        {
            return _DbContext.FrzPackingGroup_L(obj);
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesIn(FrzPackingAssistanceLineInProcess obj)
        {
            return _DbContext.FrzPackingGroup_ListLinesIn(obj);
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesOut(FrzPackingAssistanceLineOutProcess obj)
        {
            return _DbContext.FrzPackingGroup_ListLinesOut(obj);
        }
    }
}
