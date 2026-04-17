using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Programming Storage

        #region Programming Storage - Paginated
        DataTableAdapter TasProgrammingStorage_P(DataTableRequest dt);
        #endregion

        #region Programming Storage - Grabar
        TasProgrammingStorage TasProgrammingStorage_Save(TasProgrammingStorage obj);
        #endregion

        #region Programming Storage - Duplicar registro
        TasProgrammingStorage TasProgrammingStorage_Duplicate(TasProgrammingStorage obj);
        #endregion

        #region Programming Storage - Delete registro
        TasProgrammingStorage TasProgrammingStorage_D(TasProgrammingStorage obj);
        #endregion

        #region Programming Storage - ObtenerDetalle
        List<TasProgrammingStorageDetailCE> TasProgrammingStorage_S(TasProgrammingStorageFilter obj);
        #endregion

        #endregion

        #region Reception Storage - Save
        TasReceptionStorage TasReceptionStorage_Save(TasReceptionStorage obj);
        #endregion

        #region Reception Storage - Paginated
        DataTableAdapter TasReceptionStorage_P(DataTableRequest dt);
        #endregion

        #region Reception Storage - ObtenerDetalle
        List<TasReceptionStorageDetailCE> TasReceptionStorage_S(TasProgrammingStorageFilter obj);
        #endregion

        #region Reception Storage - Anular Item detalle
        TasProgrammingStorageDetail TasRceptionStorageDetail_Anulate(TasProgrammingStorageDetail obj);
        #endregion


    }
}
