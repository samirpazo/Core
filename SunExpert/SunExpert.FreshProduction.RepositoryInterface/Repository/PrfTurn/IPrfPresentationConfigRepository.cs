using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Paginacion
        DataTableAdapter PrfPresentationConfig_P(DataTableRequest obj);
        #endregion

        #region Listado de Presentacion Config
        List<PrfPresentationConfigCE> PrfPresentationConfig_List(string search);
        #endregion
    }
}
