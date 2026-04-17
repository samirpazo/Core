using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzPackingAssingBingToTable_P(DataTableRequest dt)
        {
            FrzPackingAssingBingToTableCE usr = dt.GetFilter<FrzPackingAssingBingToTableCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingAssingBingToTable_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", usr.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", usr.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingAssingBingToTableCE> list = ObjContext.Translate<FrzPackingAssingBingToTableCE>(reader).ToList();
            string espacio = "";
            foreach (var item in list)
            {
                if (item.jsonPwpID != null)
                {
                    var data = JsonConvert.DeserializeObject<List<FrzPackingWorkStationProcessCE>>(item.jsonPwpID);
                    foreach (var station in data)
                    {
                        item.PwsDescription += espacio + station.PwsDescription;
                        espacio = ", ";
                    }
                    espacio = "";
                }
            }

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
