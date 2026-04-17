using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzTemperatureHoursEthylene_P(DataTableRequest dt)
        {
            FrzTemperatureHoursEthylene usr = dt.GetFilter<FrzTemperatureHoursEthylene>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzTemperatureHoursEthylene_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzTemperatureHoursEthyleneCE> list = ObjContext.Translate<FrzTemperatureHoursEthyleneCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzTemperatureHoursEthylene> FrzTemperatureHoursEthylene_L(FrzTemperatureHoursEthylene obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzTemperatureHoursEthylene_L"
                //, SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            List<FrzTemperatureHoursEthylene> list = ObjContext.Translate<FrzTemperatureHoursEthylene>(reader).ToList();
            return list;
        }
    }
}
