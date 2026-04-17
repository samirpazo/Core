using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext
    {
        public DataTableAdapter TltTaskCondition_P(DataTableRequest dt)
        {
            TltTaskConditionFilter filter = dt.GetFilter<TltTaskConditionFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TltTaskCondition_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("TskID", filter.TskID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TltTaskConditionCE> list = ObjContext.Translate<TltTaskConditionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<TltTaskConditionCE> TltTaskCondition_L(TltTaskConditionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TltTaskCondition_L",
                     SqlHelper.SqlParameter("TskID", obj.TskID)
                );
            List<TltTaskConditionCE> list = ObjContext.Translate<TltTaskConditionCE>(reader).ToList();

            return list;
        }
    }
}
