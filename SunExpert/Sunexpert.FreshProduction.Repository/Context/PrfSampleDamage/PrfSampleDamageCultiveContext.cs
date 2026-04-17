using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfSampleDamageCultive_P(DataTableRequest dt)
        {
            PrfSampleDamageCultiveCE obj = dt.GetFilter<PrfSampleDamageCultiveCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSampleDamageCultive_P",
                      SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                SqlHelper.SqlParameter("TypeDamage", obj.TypeDamage)

                );
            int size = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<PrfSampleDamageCultiveCE>(reader).ToList(), size);

            return da;
        }
        public List<PrfSampleDamageCultiveCE> PrfSampleDamageCultive_L(int TypeCultive)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSampleDamageCultive_L",
                  SqlHelper.SqlParameter("TypeCultive", TypeCultive)
                );
            return ObjContext.Translate<PrfSampleDamageCultiveCE>(reader).ToList();

        }
    }
}
