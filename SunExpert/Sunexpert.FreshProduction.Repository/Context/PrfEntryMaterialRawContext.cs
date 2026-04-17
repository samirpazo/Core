using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region - reporte de entradas y salidos de material prima en frescos
        public List<PrfEntryMaterialRawCE> PrfEntryMaterialRaw_R(PrfEntryMaterialRawFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfEntryMaterialRaw_R",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            return ObjContext.Translate<PrfEntryMaterialRawCE>(reader).ToList();
        }
        #endregion

    }
}
