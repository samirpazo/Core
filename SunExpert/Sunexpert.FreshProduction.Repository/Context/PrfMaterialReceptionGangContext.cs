using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<prfMaterialReceptionGangCE> prfMaterialReceptionGang_search(int RcsID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "prfMaterialReceptionGang_s",
                SqlHelper.SqlParameter("@HvsID", RcsID)
                );

            List<prfMaterialReceptionGangCE> list = ObjContext.Translate<prfMaterialReceptionGangCE>(reader).ToList();

            return list;
        }
    }
}
