using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfDetailWeighedByBatch_P(DataTableRequest dt)
        {
            PrfDetailWeighedByBatchCE mR = dt.GetFilter<PrfDetailWeighedByBatchCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfDetailWeighedByBatch_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),

                // campos para filtrar datos
                SqlHelper.SqlParameter("RcfID", mR.RcfID)



                //SqlHelper.SqlParameter("BeginDate", mR.BeginDate),
                //SqlHelper.SqlParameter("EndDate", mR.EndDate)




                );
            int rp = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfDetailWeighedByBatchCE> list = ObjContext.Translate<PrfDetailWeighedByBatchCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rp);

            return dta;
        }
    }
}
