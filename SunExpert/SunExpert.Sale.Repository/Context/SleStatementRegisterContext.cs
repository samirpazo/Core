using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleStatementRegister_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<SleStatementFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SleStatementRegister_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("Send", filter.Send),
                    SqlHelper.SqlParameter("Exist", filter.ExistC),
                    SqlHelper.SqlParameter("DateBegin", filter.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SleStatementRegisterCE> list = ObjContext.Translate<SleStatementRegisterCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public SleStatementRegister SleStatementRegister_L(SleStatementRegisterFilter obj)
        {
            SleStatementRegister result = null;

            using (var reader = SqlHelper.ExecuteDataReader(
                this,
                "SleStatementRegister_L",
                SqlHelper.SqlParameter("StrID", obj.StrID)
            ))
            {
                // 🔹 1. Padre
                result = ObjContext.Translate<SleStatementRegister>(reader).FirstOrDefault();

                // 🔹 2. Hijos (siguiente result set)
                if (reader.NextResult() && result != null)
                {
                    var details = ObjContext.Translate<SleStatement>(reader).ToList();
                    result.itemsDetail = details;
                }
            }

            return result;
        }

    }
}
