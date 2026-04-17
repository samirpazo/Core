using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter SupplyingOfLots_P(DataTableRequest dt)
        {
            SupplyingOfLotsFilter obj = dt.GetFilter<SupplyingOfLotsFilter>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfSupplyingOfLots_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("BeginDate", obj.BeginDate),
                SqlHelper.SqlParameter("EndDate", obj.EndDate),
                SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)

                );
            int rp = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SupplyingOfLots> list = ObjContext.Translate<SupplyingOfLots>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rp);

            return dta;
        }

        public void SupplyingOfLots_Save(int SppID, int requestID)
        {
            SqlHelper.ExecuteDataReader(
                this
                , "SupplyingOfLots_Save"
                , SqlHelper.SqlParameter("SppID", SppID)
                , SqlHelper.SqlParameter("requestID", requestID)
            );
        }

    }
}
