using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository

    {
        public DataTable PrfReceptionFreshUnload_R(PrfReceptionFreshUnloadCE obj)
        {
            return _DbContext.PrfReceptionFreshUnload_R(obj);
        }
        public DataTableAdapter PrfReceptionFreshUnload_P(DataTableRequest obj)
        {
            return _DbContext.PrfReceptionFreshUnload_P(obj);
        }

        #region - verificar si la reception ya tiene un inicio de descarga
        public PrfReceptionFreshUnloadCE PrfReceptionFreshUnload_SearchByRcfID(int RcfID)
        {
            return _DbContext.PrfReceptionFreshUnload_SearchByRcfID(RcfID);
        }
        #endregion

        #region - obtener flujo de un camion por numero de guia
        public List<PrfReceptionFreshUnloadExcelCE> PrfReceptionFreshUnload_L(PrfReceptionFreshUnloadFilter obj)
        {
            return _DbContext.PrfReceptionFreshUnload_L(obj);
        }
        #endregion

        #region Reception Unload - Cargar Guia de Remision + Placa
        public List<PrfReceptionUnloadGuideCE> PrfReceptionUnloadGuide_L(PrfReceptionUnloadGuideCE obj)
        {
            return _DbContext.PrfReceptionUnloadGuide_L(obj);
        }
        #endregion


        public int PrfReceptionUnloadGuide_GetNumberPersonByGang(int ataID)
        {
            return _DbContext.PrfReceptionUnloadGuide_GetNumberPersonByGang(ataID);
        }
    }
}
