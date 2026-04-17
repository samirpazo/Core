using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfCreateLayetteCE> SelectPallet()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "PrfLotProdSupplyPalletSend_List");
            List<PrfCreateLayetteCE> list = ObjContext.Translate<PrfCreateLayetteCE>(reader).ToList();
            return list;
        }
    }
}
