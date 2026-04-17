using System.Collections.Generic;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.DinningHall.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public DataTableAdapter DghBalanceDinningRoom_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<DghBalanceDinningRoomFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "DghBalanceDinningRoom_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("TypeWorker", filter.TypeWorker),
                    SqlHelper.SqlParameter("BeginDate", filter.BeginDate),
                    SqlHelper.SqlParameter("EndDate", filter.EndDate)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<DghBalanceDinningRoomCE> list = ObjContext.Translate<DghBalanceDinningRoomCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
