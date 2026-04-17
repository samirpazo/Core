using System.Collections.Generic;
using System.Linq;
using Sunexpert.Treasury.Domain.Customize;
using Sunexpert.Treasury.Domain.Entity;
using Sunexpert.Treasury.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.Treasury.Repository
{
    public partial class TreasuryContext
    {
        public List<TrsPaymentScheduling> TrsPaymentScheduling_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "TrsPaymentScheduling_L"
               );

            List<TrsPaymentScheduling> list = ObjContext.Translate<TrsPaymentScheduling>(reader).ToList();

            return list;
        }

        public List<TrsPaymentSchedulingDetail> TrsPaymentSchedulingPays_List(int PsgId)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TrsPaymentSchedulingPays_List"
                 , SqlHelper.SqlParameter("PsgId", PsgId)
            );
            List<TrsPaymentSchedulingDetail> list = ObjContext.Translate<TrsPaymentSchedulingDetail>(reader).ToList();
            return list;

        }

        public List<TrsScheduledPayments> TrsPaymentScheduling_LP()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "TrsPaymentScheduling_LP"
               );

            List<TrsScheduledPayments> list = ObjContext.Translate<TrsScheduledPayments>(reader).ToList();

            return list;
        }

        public DataTableAdapter TrsPaymentScheduling_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<TrsPaymentSchedulingFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TrsPaymentScheduling_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("PsgAccount", filter.PsgAccount),
                    SqlHelper.SqlParameter("PsgDateDesde", filter.PsgDateDesde),
                    SqlHelper.SqlParameter("PsgDateHasta", filter.PsgDateHasta)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TrsPaymentSchedulingCE> list = ObjContext.Translate<TrsPaymentSchedulingCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
