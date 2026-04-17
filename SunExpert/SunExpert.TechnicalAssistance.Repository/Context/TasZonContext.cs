using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasZonByPagination(DataTableRequest dt)
        {
            TasZonCE usr = dt.GetFilter<TasZonCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasZonCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<TasZonCE> list = ObjContext.Translate<TasZonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<TasZon> Zon_List(string Search)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasZon_List",
                SqlHelper.SqlParameter("@Search", Search)
                );
            List<TasZon> list = ObjContext.Translate<TasZon>(reader).ToList();
            return list;
        }
    }
}
