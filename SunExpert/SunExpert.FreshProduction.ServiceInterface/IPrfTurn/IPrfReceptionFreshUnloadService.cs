using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        void PrfReceptionFreshUnload_Save(PrfReceptionFreshUnload obj);
        DataTable PrfReceptionFreshUnload_R(PrfReceptionFreshUnloadCE obj);
        DataTableAdapter PrfReceptionFreshUnload_P(DataTableRequest obj);

        #region - verificar si la reception ya tiene un inicio de descarga
        PrfReceptionFreshUnloadCE PrfReceptionFreshUnload_SearchByRcfID(int RcfID);
        #endregion

        #region - obtener flujo de un camion por numero de guia
        List<PrfReceptionFreshUnloadExcelCE> PrfReceptionFreshUnload_L(PrfReceptionFreshUnloadFilter obj);
        #endregion



        #region Reception Unload - Cargar Guia de Remision + Placa
        List<PrfReceptionUnloadGuideCE> PrfReceptionUnloadGuide_L(PrfReceptionUnloadGuideCE obj);
        #endregion

        #region Reception Unload -Parada de cuardrillas
        PrfReceptionFreshUnloadStop PrfReceptionFreshStopUnload_S(PrfReceptionFreshUnloadStop obj);
        #endregion


        int PrfReceptionUnloadGuide_GetNumberPersonByGang(int AtaID);
    }
}
