using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Paginacion
        public DataTableAdapter PrfPresentationConfig_P(DataTableRequest obj)
        {
            return _DbContext.PrfPresentationConfig_P(obj);
        }
        #endregion

        #region Listado de Presentacion Config
        public List<PrfPresentationConfigCE> PrfPresentationConfig_List(string search)
        {
            return _DbContext.PrfPresentationConfig_List(search);
        }
        #endregion
    }
}
