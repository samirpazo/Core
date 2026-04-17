using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Filter;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        public DataTableAdapter TltCheckList_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<TltCheckListFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TltCheckList_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("UsrID", filter.UsrID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltCheckListCE> list = ObjContext.Translate<TltCheckListCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
