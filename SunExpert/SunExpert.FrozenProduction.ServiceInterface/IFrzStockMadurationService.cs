using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzStockMadurationCE> FrzStockMaduration_List();

        #region kardex de maduración
        DataTableAdapter FrzKardexMaturation_P(DataTableRequest dt);
        #endregion

    }
}
