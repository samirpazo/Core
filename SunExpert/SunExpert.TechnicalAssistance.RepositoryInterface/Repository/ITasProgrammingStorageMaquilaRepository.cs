using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        #region Programming Storage

        #region Programming Storage - Paginated
        DataTableAdapter TasProgrammingStorageMaquila_P(DataTableRequest dt);
        #endregion

        #region Programming Storage - ObtenerDetalle
        List<TasProgrammingStorageMaquilaDetailCE> TasProgrammingStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj);
        #endregion

        #region Reception Storage - Paginated
        DataTableAdapter TasReceptionStorageMaquila_P(DataTableRequest dt);
        #endregion

        #region Programming Storage - Delete registro
        TasProgrammingStorageMaquila TasProgrammingStorageMaquila_D(TasProgrammingStorageMaquila obj);
        #endregion

        #region Programming Storage - Duplicar registro
        TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Duplicate(TasProgrammingStorageMaquila obj);
        #endregion


        #endregion

        #region Reception Storage - ObtenerDetalle
        List<TasReceptionStorageDetailCE> TasReceptionStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj);
        #endregion

        #region Reception Storage - Anular Item detalle
        TasProgrammingStorageMaquilaDetail TasRceptionStorageMaquilaDetail_Anulate(TasProgrammingStorageMaquilaDetail obj);
        #endregion
    }
}
