using System.Collections.Generic;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {

        public DataTableAdapter ExtTransportLine_P(DataTableRequest dtr)
        {

            //ExtTransportLineCE trl = dtr.GetFilter<ExtTransportLineCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "ExtTransportLine_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
            //SqlHelper.SqlParameter("TtlID", trl.TtlID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtTransportLineCE> list = ObjContext.Translate<ExtTransportLineCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }



    }
}
