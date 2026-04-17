using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Guardar
        FrzConditioningRole FrzConditioningRole_Save(FrzConditioningRole obj);
        #endregion

        #region Paginar
        DataTableAdapter FrzConditioningRole_P(DataTableRequest dr);
        #endregion

        List<FrzConditioningRoleCE> FrzConditioningRole_L(FrzConditioningRoleCE obj);
    }
}
