using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzStockMadurationCE> FrzStockMaduration_List();

        #region kardex de maduración
        DataTableAdapter FrzKardexMaturation_P(DataTableRequest dt);
        #endregion

    }
}
