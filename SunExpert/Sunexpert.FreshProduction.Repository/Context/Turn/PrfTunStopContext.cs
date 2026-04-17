using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfTurnStop_P(DataTableRequest dt)
        {
            PrfTurnStopCE usr = dt.GetFilter<PrfTurnStopCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTurnStop_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("TrnID", usr.TrnID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfTurnStopCE> list = ObjContext.Translate<PrfTurnStopCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
