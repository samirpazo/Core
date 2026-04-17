using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter ProcessLayette_P(DataTableRequest dtr)
        {
            //PrfProcessLayetteCE usr = dtr.GetFilter<PrfProcessLayetteCE>();
            var reader = SqlHelper.ExecuteDataReader(this, "PrfProcessLayetteCE_P",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText)
                //SqlHelper.SqlParameter("MiFiltro",usr.LayID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfProcessLayetteCE> list = ObjContext.Translate<PrfProcessLayetteCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}
