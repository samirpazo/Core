using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasWarehouseEntranceDetail_P(DataTableRequest dt)
        {
            TasWarehouseEntranceDetailCE tcs = dt.GetFilter<TasWarehouseEntranceDetailCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasWarehouseEntranceDetail_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("WreID", tcs.WreID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasWarehouseEntranceDetailCE> list = ObjContext.Translate<TasWarehouseEntranceDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;

        }


    }
}
