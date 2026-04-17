using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfReasonableExpectations_P(DataTableRequest dtr)
        {
            PrfReasonableExpectationsCE usr = dtr.GetFilter<PrfReasonableExpectationsCE>();

            var reader = SqlHelper.ExecuteDataReader(this, "PrfReasonableExpectations_P",
                SqlHelper.SqlParameter("length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText),
                SqlHelper.SqlParameter("TypeProductivityMeasurement", usr.TypeProductivityMeasurement)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfReasonableExpectationsCE> list = ObjContext.Translate<PrfReasonableExpectationsCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

    }
}
