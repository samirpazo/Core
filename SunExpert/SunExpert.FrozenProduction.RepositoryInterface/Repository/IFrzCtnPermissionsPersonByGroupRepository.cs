using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCtnPermissionsPersonByGroup_P(DataTableRequest dt);

        List<FrzCtnPermissionsPersonByGroupCE> FrzCtnGroupsInProduction_L(FrzCtnPermissionsPersonByGroupCE obj);

        List<FrzCtnPermissionsPersonByGroupCE> FrzCtnPermissionsPersonByGroup_List(FrzCtnPermissionsPersonByGroup obj);

        void FrzCtnPermissionsPersonByGroupMobile_Save(FrzCtnPermissionsPersonByGroupSaveMobile usr);

        List<FrzCtnPermissionsRankingCE> FrzCtnPermissionsPersonByGroup_Ranking(FrzCtnPermissionsRankingFilter filter);
    }
}
