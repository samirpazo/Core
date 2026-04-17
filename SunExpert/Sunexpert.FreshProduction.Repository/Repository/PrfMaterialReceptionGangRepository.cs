using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<prfMaterialReceptionGangCE> prfMaterialReceptionGang_search(int RcsID)
        {
            return _DbContext.prfMaterialReceptionGang_search(RcsID);
        }
    }
}
