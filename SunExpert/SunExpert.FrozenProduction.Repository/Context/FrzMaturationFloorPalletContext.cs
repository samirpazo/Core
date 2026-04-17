using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region paginar las parihuelas que ya salieron de camara, tunel, ambiente o californiano
        public DataTableAdapter FrzMaturationFloorPallet_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader
                (
                    this
                    , "FrzMaturationFloorPallet_P"
                    , SqlHelper.SqlParameter("Length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzMaturationFloorPalletCE> list = ObjContext.Translate<FrzMaturationFloorPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);

            return dta;
        }
        #endregion

    }
}
