using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Paginado
        public DataTableAdapter FrzConditioningRole_P(DataTableRequest dt)
        {
            return _DbContext.FrzConditioningRole_P(dt);
        }
        #endregion

        public List<FrzConditioningRoleCE> FrzConditioningRole_L(FrzConditioningRoleCE obj)
        {
            return _DbContext.FrzConditioningRole_L(obj);
        }
    }
}
