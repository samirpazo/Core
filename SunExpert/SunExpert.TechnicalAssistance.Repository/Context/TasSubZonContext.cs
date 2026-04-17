using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasSubZonByPagination(DataTableRequest dt)
        {
            TasSubZonCE usr = dt.GetFilter<TasSubZonCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasSubZoneCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("ZonID", usr.ZonID)
            // , SqlHelper.SqlParameter("IsPrimary", usr.IsPrimary)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasSubZonCE> list = ObjContext.Translate<TasSubZonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TasSubZon> SubZon_List(int ZonID, string Search)
        {
            //ZonID = 14;
            // Search ="Sub Zona";
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasSubZon_List",
                SqlHelper.SqlParameter("@ZonID", ZonID),
                SqlHelper.SqlParameter("@SzoDescription", Search));
            List<TasSubZon> list = ObjContext.Translate<TasSubZon>(reader).ToList();
            return list;
        }
    }
}
