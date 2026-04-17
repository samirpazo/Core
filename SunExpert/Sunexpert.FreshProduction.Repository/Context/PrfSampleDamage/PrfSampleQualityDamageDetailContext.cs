using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfSampleQualityDamageCE> PrfSampleQualityDamageDetail_SumGroup(int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfSampleQualityDamageDetail_SumGroup",
                    SqlHelper.SqlParameter("RcfID", RcfID)
                );

            return ObjContext.Translate<PrfSampleQualityDamageCE>(reader).ToList();
        }
    }
}
