using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Programming Storage

        #region Programming Storage - Paginated
        DataTableAdapter TasProgrammingStorageMaquila_P(DataTableRequest dt);
        #endregion

        #region Programming Storage - Grabar
        TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Save(TasProgrammingStorageMaquila obj);
        #endregion

        #region Programming Storage - Duplicar registro
        TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Duplicate(TasProgrammingStorageMaquila obj);
        #endregion

        #region Programming Storage - Delete registro
        TasProgrammingStorageMaquila TasProgrammingStorageMaquila_D(TasProgrammingStorageMaquila obj);
        #endregion

        #region Programming Storage - ObtenerDetalle
        List<TasProgrammingStorageMaquilaDetailCE> TasProgrammingStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj);
        #endregion

        #endregion

        #region Reception Storage - Save
        TasReceptionStorage TasReceptionStorageMaquila_Save(TasReceptionStorage obj);
        #endregion

        #region Reception Storage - Paginated
        DataTableAdapter TasReceptionStorageMaquila_P(DataTableRequest dt);
        #endregion

        #region Reception Storage - ObtenerDetalle
        List<TasReceptionStorageDetailCE> TasReceptionStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj);
        #endregion

        #region Reception Storage - Anular Item detalle
        TasProgrammingStorageMaquilaDetail TasRceptionStorageMaquilaDetail_Anulate(TasProgrammingStorageMaquilaDetail obj);
        #endregion
        TasProgrammingStorageMaquila_SaveDirect TasProgrammingStorageMaquila_SaveDirect(TasProgrammingStorageMaquila_SaveDirect obj);


    }
}
