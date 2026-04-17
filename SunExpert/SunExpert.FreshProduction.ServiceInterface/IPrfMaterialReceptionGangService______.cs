using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<prfMaterialReceptionGangCE> prfMaterialReceptionGang_search(int RcsID);

        PrfMaterialReceptionGang PrfMaterialReceptionGang_save(PrfMaterialReceptionGang obj);
    }
}
