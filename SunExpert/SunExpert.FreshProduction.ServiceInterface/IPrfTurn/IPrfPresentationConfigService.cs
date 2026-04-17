using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Paginacion
        DataTableAdapter PrfPresentationConfig_P(DataTableRequest obj);
        #endregion

        #region Guardar
        PrfPresentationConfig PrfPresentationConfig_Save(PrfPresentationConfig obj);
        #endregion

        #region Listado de Presentaciones Config
        List<PrfPresentationConfigCE> PrfPresentationConfig_List(string search);
        #endregion
    }
}
