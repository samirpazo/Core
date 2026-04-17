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
        public DataTableAdapter FrzPackingSealersBag_P(DataTableRequest dt)
        {
            FrzPackingSealersBag usr = dt.GetFilter<FrzPackingSealersBag>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingSealersBag_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingSealersBagCE> list = ObjContext.Translate<FrzPackingSealersBagCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingSealersBagCE> FrzPackingSealersBag_L(FrzPackingSealersBag fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingSealersBag_L");

            List<FrzPackingSealersBagCE> list = ObjContext.Translate<FrzPackingSealersBagCE>(reader).ToList();
            return list;
        }
    }
}
