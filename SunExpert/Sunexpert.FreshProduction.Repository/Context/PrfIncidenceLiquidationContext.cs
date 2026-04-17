using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfIncidenceLiquidationByPagination(DataTableRequest dt)
        {
            PrfIncidenceLiquidationCE usr = dt.GetFilter<PrfIncidenceLiquidationCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfIncidenceLiquidation_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfIncidenceLiquidationCE> list = ObjContext.Translate<PrfIncidenceLiquidationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<PrfLiquidationOV> Liquidation_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfLiquidationOV_List");
            List<PrfLiquidationOV> list = ObjContext.Translate<PrfLiquidationOV>(reader).ToList();
            return list;
        }

    }
}

