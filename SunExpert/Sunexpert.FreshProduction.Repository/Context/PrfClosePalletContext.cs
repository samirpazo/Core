using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfClosePallet> PrfClosePallet_L(PrfClosePalletFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "PrfClosePallet_L",
                    SqlHelper.SqlParameter("TypeDestine", obj.TypeDestine),
                    SqlHelper.SqlParameter("Search", obj.Search)
               );

            List<PrfClosePallet> list = ObjContext.Translate<PrfClosePallet>(reader).ToList();

            return list;
        }
    }
}
