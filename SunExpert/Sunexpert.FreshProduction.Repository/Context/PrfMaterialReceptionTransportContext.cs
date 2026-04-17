using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfMaterialReceptionTransportCE> PrfMaterialReceptionTransport_search(int RcsID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "prfMaterialReceptionTransport_s",
                SqlHelper.SqlParameter("@HvsID", RcsID)
                );

            List<PrfMaterialReceptionTransportCE> list = ObjContext.Translate<PrfMaterialReceptionTransportCE>(reader).ToList();

            return list;
        }
    }
}
