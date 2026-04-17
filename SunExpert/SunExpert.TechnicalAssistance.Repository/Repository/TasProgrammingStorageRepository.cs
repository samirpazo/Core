using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region Programming Storage

        #region Programming Storage - Paginated

        public DataTableAdapter TasProgrammingStorage_P(DataTableRequest dt)
        {
            return _DbContext.TasProgrammingStorage_P(dt);
        }

        #endregion

        #region Programming Storage - ObtenerDetalle

        public List<TasProgrammingStorageDetailCE> TasProgrammingStorage_S(TasProgrammingStorageFilter obj)
        {
            return _DbContext.TasProgrammingStorage_S(obj);
        }

        #endregion

        #region Reception Storage - Paginated

        public DataTableAdapter TasReceptionStorage_P(DataTableRequest dt)
        {
            return _DbContext.TasReceptionStorage_P(dt);
        }

        #endregion

        #region Reception Storage - ObtenerDetalle

        public List<TasReceptionStorageDetailCE> TasReceptionStorage_S(TasProgrammingStorageFilter obj)
        {
            return _DbContext.TasReceptionStorage_S(obj);
        }

        #endregion

        #region Reception Storage - Delete
        public TasProgrammingStorage TasProgrammingStorage_D(TasProgrammingStorage obj)
        {
            return _DbContext.TasProgrammingStorage_D(obj);
        }
        #endregion

        #region Programming Storage - Duplicar registro
        public TasProgrammingStorage TasProgrammingStorage_Duplicate(TasProgrammingStorage obj)
        {
            return _DbContext.TasProgrammingStorage_Duplicate(obj);
        }
        #endregion

        #region Reception Storage - Anular Item detalle
        public TasProgrammingStorageDetail TasRceptionStorageDetail_Anulate(TasProgrammingStorageDetail obj)
        {
            return _DbContext.TasRceptionStorageDetail_Anulate(obj);
        }
        #endregion



        #endregion

    }
}
