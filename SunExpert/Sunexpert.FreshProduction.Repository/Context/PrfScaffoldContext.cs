using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    //public class PrfScaffoldContext
    public partial class FreshProductionContext
    {
        public List<PrfScaffold> PrfScaffold_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "PrfScaffold_L"
               //,SqlHelper.SqlParameter("", )
               );

            List<PrfScaffold> list = ObjContext.Translate<PrfScaffold>(reader).ToList();

            return list;
        }

        public DataTableAdapter PrfScaffold_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<PrfScaffoldFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfScaffold_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("ScfCode", filter.ScfCode)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfScaffoldCE> list = ObjContext.Translate<PrfScaffoldCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
