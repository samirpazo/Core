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
        public DataTableAdapter FrzPackingLines_P(DataTableRequest dt)
        {
            FrzPackingLines usr = dt.GetFilter<FrzPackingLines>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingLines_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                 , SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingLinesCE> list = ObjContext.Translate<FrzPackingLinesCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingLinesCE> FrzPackingLines_L(FrzPackingLines fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingLines_L");

            List<FrzPackingLinesCE> list = ObjContext.Translate<FrzPackingLinesCE>(reader).ToList();
            return list;
        }

        public List<FrzPackingLinesCE> FrzPackingLines_L_Active(FrzPackingLines fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingLines_L_Active"
             , SqlHelper.SqlParameter("TypeCultive", fas.TypeCultive));

            List<FrzPackingLinesCE> list = ObjContext.Translate<FrzPackingLinesCE>(reader).ToList();
            return list;
        }


    }
}
