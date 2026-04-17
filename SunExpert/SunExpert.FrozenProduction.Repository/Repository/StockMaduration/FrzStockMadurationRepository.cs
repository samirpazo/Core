using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzStockMadurationCE> FrzStockMaduration_List()
        {
            return _DbContext.FrzStockMaduration_List();
        }


        #region kardex de maduración
        public DataTableAdapter FrzKardexMaturation_P(DataTableRequest dt)
        {

            return _DbContext.FrzKardexMaturation_P(dt);

        }
        #endregion


    }
}
