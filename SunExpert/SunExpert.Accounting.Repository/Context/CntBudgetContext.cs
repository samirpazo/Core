using SunExpert.Accounting.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingContext
    {
        public DataTableAdapter CntBudget_P(DataTableRequest dtr)
        {
            CntBudgetCE filter = dtr.GetFilter<CntBudgetCE>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "CntBudget_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("AreID", filter.AreID),
                    SqlHelper.SqlParameter("DateBegin", filter.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", filter.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<CntBudgetCE> list = ObjContext.Translate<CntBudgetCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public List<CntBudgetDetailCE> CntBudgetDetail_L(CntBudgetDetailCE dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "CntbudgetDetail_L"
                , SqlHelper.SqlParameter("BgtID", dr.BgtID)
                );
            var list = ObjContext.Translate<CntBudgetDetailCE>(reader).ToList();
            return list;
        }

    }
}
