using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfLotDiscartRework_P(DataTableRequest dtr)
        {

            ReworkCE obj = dtr.GetFilter<ReworkCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotDiscartRework_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),

                    SqlHelper.SqlParameter("TypeShip", obj.TypeShip),
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant),
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                     SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd)

                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ReworkCE> list = ObjContext.Translate<ReworkCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
