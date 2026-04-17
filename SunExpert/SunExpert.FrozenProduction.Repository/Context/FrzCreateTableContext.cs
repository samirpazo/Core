using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCreateTable_P(DataTableRequest dt)
        {
            FrzCreateTableCE usr = dt.GetFilter<FrzCreateTableCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCreateTable_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CecID", usr.CecID)
                , SqlHelper.SqlParameter("LncID", usr.LncID)
                , SqlHelper.SqlParameter("typeCultive", usr.typeCultive)
                , SqlHelper.SqlParameter("CttStatus", usr.CttStatus)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzCreateTableCE> list = ObjContext.Translate<FrzCreateTableCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzCreateTableCE> FrzTablesLineas_L(FrzCreateTableCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzTablesLineas_L"
               //, SqlHelper.SqlParameter("LncDescription", obj.LncDescription)
               );

            return ObjContext.Translate<FrzCreateTableCE>(reader).ToList();
        }

        #region Lista de mesas en proceso
        public List<FrzCreateTableCE> FrzCreateTable_InProcess(FrzCreateTableFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzCreateTable_InProcess"
              , SqlHelper.SqlParameter("DlpID", fil.DlpID)
              );

            return ObjContext.Translate<FrzCreateTableCE>(reader).ToList();
        }
        #endregion

    }
}
