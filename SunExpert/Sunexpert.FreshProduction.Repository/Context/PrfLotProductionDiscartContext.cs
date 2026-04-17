using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;



namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrLotProductionDiscartByPagination(DataTableRequest dt)
        {
            PrfLotProductionDiscartCE usr = dt.GetFilter<PrfLotProductionDiscartCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProductionDiscart_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<PrfLotProductionDiscartCE> list = ObjContext.Translate<PrfLotProductionDiscartCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<PrfDetailaDiscartLprCE> LotDetailDiscartLpr_List(int lote)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfDetailDiscartLpr_List"
                  , SqlHelper.SqlParameter("DisLprID", lote)
                );
            List<PrfDetailaDiscartLprCE> list = ObjContext.Translate<PrfDetailaDiscartLprCE>(reader).ToList();
            return list;
        }

        public List<PrfLotProduction_LotDiscartCE> PrfLotProduction_LotDiscart_List(int lotediscart)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfLotProduction_LotDiscart_List"
                  , SqlHelper.SqlParameter("DisLprID", lotediscart)
                );
            List<PrfLotProduction_LotDiscartCE> list = ObjContext.Translate<PrfLotProduction_LotDiscartCE>(reader).ToList();
            return list;
        }

    }
}

