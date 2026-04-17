using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzExportPalletDetail_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzExportPalletDetail_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzExportPalletDetailCE> list = ObjContext.Translate<FrzExportPalletDetailCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzExportPalletDetailCE> FrzExportPalletDetail_List(int ExpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzExportPalletDetail_List",
                    SqlHelper.SqlParameter("ExpID", ExpID)
                );

            return ObjContext.Translate<FrzExportPalletDetailCE>(reader).ToList();
        }





    }
}
