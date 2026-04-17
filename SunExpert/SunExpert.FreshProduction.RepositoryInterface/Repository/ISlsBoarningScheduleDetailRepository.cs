using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter SlsBoarningScheduleDetail_P(DataTableRequest dt);
        List<SlsBoarningScheduleDetailCE> SlsBoarningScheduleDetail_List(int BosID);
    }
}
