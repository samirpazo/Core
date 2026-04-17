using SunExpert.Accounting.Domain.Customize;
using SunExpert.Accounting.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Linq;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingContext
    {
        public DataTableAdapter CntAccountingPeriod_P(DataTableRequest obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "CntAccountingPeriod_P",
                SqlHelper.SqlParameter("length", obj.length),
                SqlHelper.SqlParameter("Start", obj.start),
                SqlHelper.SqlParameter("Column", obj.orderColumn),
                SqlHelper.SqlParameter("Dir", obj.orderDir),
                SqlHelper.SqlParameter("Search", obj.searchText)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            var list = ObjContext.Translate<CntAccountingPeriodCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(obj.draw, list, rt);
            return dta;
        }

        public CntAccountingPeriodResponseCE CntAccountingPeriod_Save(CntAccountingPeriod obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "CntAccountingPeriod_I",
                SqlHelper.SqlParameter("CjnYear", obj.CjnYear),
                SqlHelper.SqlParameter("CjnMonth", obj.CjnMonth),
                SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                SqlHelper.SqlParameter("BeginDate", obj.BeginDate),
                SqlHelper.SqlParameter("EndDate", obj.EndDate)
            );

            var result = ObjContext.Translate<CntAccountingPeriodResponseCE>(reader).FirstOrDefault();
            return result;
        }

    }
}
