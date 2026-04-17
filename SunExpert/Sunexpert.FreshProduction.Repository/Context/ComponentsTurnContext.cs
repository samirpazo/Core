using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfTurnCE> ListTurn()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "PrfTurn_List");
            List<PrfTurnCE> list = ObjContext.Translate<PrfTurnCE>(reader).ToList();
            return list;

        }
    }
}
