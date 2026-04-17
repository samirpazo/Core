using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        #region Group Zon - Pagination
        public DataTableAdapter TasGroupZon_P(DataTableRequest dtr)
        {

            TasGroupZonCE obj = dtr.GetFilter<TasGroupZonCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasGroupZon_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("TypeZon", obj.TypeZon)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasGroupZonCE> list = ObjContext.Translate<TasGroupZonCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }
        #endregion


        public List<TasGroupZonCE> TasGroupZon_L(TasGroupZonCE flt)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasGroupZon_P"
                //, SqlHelper.SqlParameter("Length", "-1")
                , SqlHelper.SqlParameter("TypeZon", flt.TypeZon)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasGroupZonCE> list = ObjContext.Translate<TasGroupZonCE>(reader).ToList();
            return list;

        }
    }
}
