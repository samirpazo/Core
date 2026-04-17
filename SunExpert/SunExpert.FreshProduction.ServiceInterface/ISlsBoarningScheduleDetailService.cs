using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter SlsBoarningScheduleDetail_P(DataTableRequest dr);
        SlsBoarningScheduleDetail SlsBoarningScheduleDetail_S(SlsBoarningScheduleDetail bos);
        List<SlsBoarningScheduleDetailCE> SlsBoarningScheduleDetail_List(int BosID);

    }
}
