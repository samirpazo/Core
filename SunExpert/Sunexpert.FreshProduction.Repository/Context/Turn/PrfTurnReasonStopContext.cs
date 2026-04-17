using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfTurnReasonStopCE> PrfTurnReasonStop_L(int TypeArea, byte TypeShip)
        {
            //   PrfTurnReasonStopCE usr = dt.GetFilter<PrfTurnReasonStopCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTurnReasonStop_List"
                , SqlHelper.SqlParameter("TypeArea", TypeArea)
                , SqlHelper.SqlParameter("TypeShip", TypeShip)

                );

            List<PrfTurnReasonStopCE> list = ObjContext.Translate<PrfTurnReasonStopCE>(reader).ToList();
            return list;
        }
        public DataTableAdapter PrfTurnReasonStop_P(DataTableRequest dt)
        {
            PrfTurnReasonStopCE usr = dt.GetFilter<PrfTurnReasonStopCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTurnReasonStop_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeArea", usr.TypeArea)
                , SqlHelper.SqlParameter("TypeShip", usr.TypeShip)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfTurnReasonStopCE> list = ObjContext.Translate<PrfTurnReasonStopCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
