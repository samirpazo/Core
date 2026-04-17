using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingGroup_P(DataTableRequest dt);
        List<FrzPackingGroupDetailCE> FrzPackingGroupDetail_L(FrzPackingGroup obj);
        List<FrzPackingGroup> FrzPackingGroup_L(FrzPackingGroup obj);
        List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesIn(FrzPackingAssistanceLineInProcess obj);
        List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesOut(FrzPackingAssistanceLineOutProcess obj);
    }
}
