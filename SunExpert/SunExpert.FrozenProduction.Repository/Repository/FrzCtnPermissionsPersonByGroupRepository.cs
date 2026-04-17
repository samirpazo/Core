using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCtnPermissionsPersonByGroup_P(DataTableRequest dt)
        {
            return _DbContext.FrzCtnPermissionsPersonByGroup_P(dt);
        }

        public List<FrzCtnPermissionsPersonByGroupCE> FrzCtnGroupsInProduction_L(FrzCtnPermissionsPersonByGroupCE obj)
        {
            return _DbContext.FrzCtnGroupsInProduction_L(obj);
        }

        public List<FrzCtnPermissionsPersonByGroupCE> FrzCtnPermissionsPersonByGroup_List(FrzCtnPermissionsPersonByGroup obj)
        {
            return _DbContext.FrzCtnPermissionsPersonByGroup_List(obj);
        }

        public void FrzCtnPermissionsPersonByGroupMobile_Save(FrzCtnPermissionsPersonByGroupSaveMobile usr)
        {
            _DbContext.FrzCtnPermissionsPersonByGroupMobile_Save(usr);
        }

        public List<FrzCtnPermissionsRankingCE> FrzCtnPermissionsPersonByGroup_Ranking(FrzCtnPermissionsRankingFilter filter)
        {
            return _DbContext.FrzCtnPermissionsPersonByGroup_Ranking(filter);
        }
    }
}
