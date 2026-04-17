using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCtnPermissionsPersonByGroup FrzCtnPermissionsPersonByGroup_Save(FrzCtnPermissionsPersonByGroup obj);

        DataTableAdapter FrzCtnPermissionsPersonByGroup_P(DataTableRequest dr);

        List<FrzCtnPermissionsPersonByGroupCE> FrzCtnGroupsInProduction_L(FrzCtnPermissionsPersonByGroupCE obj);

        List<FrzCtnPermissionsPersonByGroupCE> FrzCtnPermissionsPersonByGroup_List(FrzCtnPermissionsPersonByGroup obj);

        void FrzCtnPermissionsPersonByGroupMobile_Save(FrzCtnPermissionsPersonByGroupSaveMobile usr);

        List<FrzCtnPermissionsRankingCE> FrzCtnPermissionsPersonByGroup_Ranking(FrzCtnPermissionsRankingFilter filter);
    }
}
