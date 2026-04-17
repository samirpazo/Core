using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        #region Paginado
        DataTableAdapter FrzConditioningRole_P(DataTableRequest dt);
        #endregion

        List<FrzConditioningRoleCE> FrzConditioningRole_L(FrzConditioningRoleCE obj);
    }
}
