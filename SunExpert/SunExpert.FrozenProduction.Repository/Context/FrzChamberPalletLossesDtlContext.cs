using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzChamberPalletLossesDtl_P(DataTableRequest dt)
        {
            FrzChamberPalletLossesCE usr = dt.GetFilter<FrzChamberPalletLossesCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberPalletLossesDtl_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                /*, SqlHelper.SqlParameter("PacID", usr.PacID)*/
                , SqlHelper.SqlParameter("PalletGroupID", usr.PalletGroupID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberPalletLossesCE> list = ObjContext.Translate<FrzChamberPalletLossesCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
