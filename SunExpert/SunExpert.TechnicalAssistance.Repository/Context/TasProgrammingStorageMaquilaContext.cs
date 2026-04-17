using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        #region Programming Storage

        #region Programming Storage - Paginated
        public DataTableAdapter TasProgrammingStorageMaquila_P(DataTableRequest dt)
        {

            TasProgrammingStorageMaquilaFilter obj = dt.GetFilter<TasProgrammingStorageMaquilaFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasProgrammingStorageMaquila_P"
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

            List<TasProgrammingStorageMaquilaCE> list = ObjContext.Translate<TasProgrammingStorageMaquilaCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Programming Storage - Detalle de Programacion
        public List<TasProgrammingStorageMaquilaDetailCE> TasProgrammingStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasProgrammingStorageMaquila_S"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
            );
            List<TasProgrammingStorageMaquilaDetailCE> list = ObjContext.Translate<TasProgrammingStorageMaquilaDetailCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Programming Storage - Borrar Programacion
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_D(TasProgrammingStorageMaquila obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasProgrammingStorageMaquila_D"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return obj;

        }
        #endregion

        #region Programming Storage - Duplicar Programacion
        public TasProgrammingStorageMaquila TasProgrammingStorageMaquila_Duplicate(TasProgrammingStorageMaquila obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasProgrammingStorageMaquila_Duplicate"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
            );

            return obj;

        }
        #endregion


        #endregion

        #region Reception Storage

        #region Reception Storage - Paginated
        public DataTableAdapter TasReceptionStorageMaquila_P(DataTableRequest dt)
        {

            TasProgrammingStorageMaquilaFilter obj = dt.GetFilter<TasProgrammingStorageMaquilaFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionStorageMaquila_P"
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
        public List<TasReceptionStorageDetailCE> TasReceptionStorageMaquila_S(TasProgrammingStorageMaquilaFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionStorageMaquila_S"
                , SqlHelper.SqlParameter("PseID", obj.PseID)
                , SqlHelper.SqlParameter("PseState", obj.PseState)
            );
            List<TasReceptionStorageDetailCE> list = ObjContext.Translate<TasReceptionStorageDetailCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Reception Storage - Anular Item detalle
        public TasProgrammingStorageMaquilaDetail TasRceptionStorageMaquilaDetail_Anulate(TasProgrammingStorageMaquilaDetail obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasProgrammingStorageMaquilaDetail_Anulate"
                , SqlHelper.SqlParameter("PsdID", obj.PsdID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return obj;

        }
        #endregion
        #endregion

    }
}
