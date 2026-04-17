using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region - reporte de abastecimiento de fruta
        public List<PrfSupplingFruitCE> PrfSupplingFruit_R(PrfSupplingFruitFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfSupplingFruit_R",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd),
                    SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                );

            return ObjContext.Translate<PrfSupplingFruitCE>(reader).ToList();
        }
        #endregion

    }
}
