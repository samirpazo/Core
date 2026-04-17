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
        public DataTableAdapter FrzProductionLine_P(DataTableRequest dt)
        {
            FrzProductionLineCE filter = dt.GetFilter<FrzProductionLineCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzProductionLine_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", filter.TypeCultive)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzProductionLineCE> list = ObjContext.Translate<FrzProductionLineCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzProductionLine> FrzProductionLine_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzProductionLine_L"
            //, SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            List<FrzProductionLine> list = ObjContext.Translate<FrzProductionLine>(reader).ToList();
            return list;
        }

        public List<FrzProductionLine> Gettypecultive_L(FrzProductionLine obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
            this
            , "FrzProductionLine_L"
            , SqlHelper.SqlParameter("TypeCultive", obj.typeCultive)
                );

            List<FrzProductionLine> list = ObjContext.Translate<FrzProductionLine>(reader).ToList();
            return list;
        }

    }
}
