using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfMaterialReceptionCE> PrfMaterialReception_ListByCreateLotProduction(PrfMaterialReceptionCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfMaterialReception_ListByCreateLotProduction"
                );

            List<PrfMaterialReceptionCE> list = ObjContext.Translate<PrfMaterialReceptionCE>(reader).ToList();


            return list;
        }
        public DataTableAdapter TasMaterialReception_p(DataTableRequest dt)
        {
            PrfMaterialReceptionCE mR = dt.GetFilter<PrfMaterialReceptionCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "PrfMaterialReception_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),

                // campos para filtrar datos
                SqlHelper.SqlParameter("Search", dt.searchText),

                SqlHelper.SqlParameter("BeginDate", mR.BeginDate),
                SqlHelper.SqlParameter("EndDate", mR.EndDate)
                );
            int rp = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfMaterialReceptionCE> list = ObjContext.Translate<PrfMaterialReceptionCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rp);

            return dta;
        }


    }
}
