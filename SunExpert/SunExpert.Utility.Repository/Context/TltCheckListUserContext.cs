using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        public DataTableAdapter TltCheckListUser_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<TltCheckListDetailFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TltCheckListUser_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("CktID", filter.CktID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltCheckListUserCE> list = ObjContext.Translate<TltCheckListUserCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
