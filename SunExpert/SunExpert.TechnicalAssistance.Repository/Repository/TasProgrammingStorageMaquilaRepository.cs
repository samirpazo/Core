using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region Programming Storage

        #region Programming Storage - Paginated

        public DataTableAdapter TasProgrammingStorageMaquila_P(DataTableRequest dt)
        {
            return _DbContext.TasProgrammingStorageMaquila_P(dt);
        }

        #endregion

        #region Programming Storage - ObtenerDetalle

        public List<TasProgrammingStorageMaquilaDetailCE> TasProgrammingStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj)
        {
            return _DbContext.TasProgrammingStorageMaquila_S(obj);
        }

        #endregion

        #region Reception Storage - Paginated

        public DataTableAdapter TasReceptionStorageMaquila_P(DataTableRequest dt)
        {
            return _DbContext.TasReceptionStorageMaquila_P(dt);
        }

        #endregion

        #region Reception Storage - ObtenerDetalle

        public List<TasReceptionStorageDetailCE> TasReceptionStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj)
        {
            return _DbContext.TasReceptionStorageMaquila_S(obj);
        }

        #endregion

        #region Reception Storage - Delete
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_D(TasProgrammingStorageMaquila obj)
        {
            return _DbContext.TasProgrammingStorageMaquila_D(obj);
        }
        #endregion

        #region Programming Storage - Duplicar registro
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Duplicate(TasProgrammingStorageMaquila obj)
        {
            return _DbContext.TasProgrammingStorageMaquila_Duplicate(obj);
        }
        #endregion

        #region Reception Storage - Anular Item detalle
        public TasProgrammingStorageMaquilaDetail TasRceptionStorageMaquilaDetail_Anulate(TasProgrammingStorageMaquilaDetail obj)
        {
            return _DbContext.TasRceptionStorageMaquilaDetail_Anulate(obj);
        }
        #endregion



        #endregion

    }
}
