using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnAccessProfitPayment_P(DataTableRequest dt)
        {
            HmnAccesProfitPaymentCE filter = dt.GetFilter<HmnAccesProfitPaymentCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngAccessProfitPayment_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)

                 , SqlHelper.SqlParameter("AppDate", filter.AppDate)
                   , SqlHelper.SqlParameter("AreID", filter.AreID)

           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnAccesProfitPaymentCE> list = ObjContext.Translate<HmnAccesProfitPaymentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
