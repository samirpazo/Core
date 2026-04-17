using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        #region Programming Storage

        #region Programming Storage - Paginated
        public DataTableAdapter TasProgrammingStorage_P(DataTableRequest dt)
        {

            TasProgrammingStorageFilter obj = dt.GetFilter<TasProgrammingStorageFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasProgrammingStorage_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("PseState", obj.PseState)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasProgrammingStorageCE> list = ObjContext.Translate<TasProgrammingStorageCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Programming Storage - Detalle de Programacion
        public List<TasProgrammingStorageDetailCE> TasProgrammingStorage_S(TasProgrammingStorageFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasProgrammingStorage_S"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
            );
            List<TasProgrammingStorageDetailCE> list = ObjContext.Translate<TasProgrammingStorageDetailCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Programming Storage - Borrar Programacion
        public TasProgrammingStorage TasProgrammingStorage_D(TasProgrammingStorage obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasProgrammingStorage_D"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return obj;

        }
        #endregion

        #region Programming Storage - Duplicar Programacion
        public TasProgrammingStorage TasProgrammingStorage_Duplicate(TasProgrammingStorage obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasProgrammingStorage_Duplicate"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
            );

            return obj;

        }
        #endregion


        #endregion

        #region Reception Storage

        #region Reception Storage - Paginated
        public DataTableAdapter TasReceptionStorage_P(DataTableRequest dt)
        {

            TasProgrammingStorageFilter obj = dt.GetFilter<TasProgrammingStorageFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionStorage_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PseState", obj.PseState)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TptEnrollment", obj.TptEnrollment)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasReceptionStorageCE> list = ObjContext.Translate<TasReceptionStorageCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Reception Storage - Detalle
        public List<TasReceptionStorageDetailCE> TasReceptionStorage_S(TasProgrammingStorageFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionStorage_S"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
                , SqlHelper.SqlParameter("PseState", obj.PseState)
            );
            List<TasReceptionStorageDetailCE> list = ObjContext.Translate<TasReceptionStorageDetailCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Reception Storage - Anular Item detalle
        public TasProgrammingStorageDetail TasRceptionStorageDetail_Anulate(TasProgrammingStorageDetail obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasProgrammingStorageDetail_Anulate"
                , SqlHelper.SqlParameter("PsdID", obj.PsdID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return obj;

        }
        #endregion
        #endregion

    }
}
