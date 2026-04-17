using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfCreatePallet_P(DataTableRequest dtr)
        {
            PrfCreatePalletCE usr = dtr.GetFilter<PrfCreatePalletCE>();
            var reader = SqlHelper.ExecuteDataReader(this, "MiSP",
                SqlHelper.SqlParameter("length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText)
                //SqlHelper.SqlParameter("",usr.PrdID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfCreatePalletCE> list = ObjContext.Translate<PrfCreatePalletCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
    }
}
