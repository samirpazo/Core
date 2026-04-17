using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region lotes rechazados por maduracion
        public List<PrfLotRejectedByMatureCE> PrfLotRejectedByMature_R(PrfLotRejectedByMatureFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotRejectedByMature_R",
                    SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                    SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            return ObjContext.Translate<PrfLotRejectedByMatureCE>(reader).ToList();
        }
        #endregion

    }
}
