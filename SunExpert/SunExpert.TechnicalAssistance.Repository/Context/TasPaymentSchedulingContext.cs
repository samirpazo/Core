using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasPaymentScheduling_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TasPaymentSchedulingFilter>();
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasPaymentScheduling_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("PrdCardNameRc", filter.PrdCardNameRc),
                SqlHelper.SqlParameter("PsgDateDesde", filter.PsgDateDesde),
                SqlHelper.SqlParameter("PsgDateHasta", filter.PsgDateHasta)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasPaymentSchedulingCE> list = ObjContext.Translate<TasPaymentSchedulingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public List<TasPaymentScheduling> TasPaymentScheduling_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasPaymentScheduling_L"
                );

            List<TasPaymentScheduling> list = ObjContext.Translate<TasPaymentScheduling>(reader).ToList();

            return list;
        }
        public List<TasScheduledPayments> TasPaymentScheduling_LR(int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasPaymentScheduling_LR",
                SqlHelper.SqlParameter("RcfID", RcfID)
                );

            List<TasScheduledPayments> list = ObjContext.Translate<TasScheduledPayments>(reader).ToList();

            return list;
        }
    }
}
