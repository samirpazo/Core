using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzPackingSealedBags_P(DataTableRequest dt);
        List<FrzPackingSealedBagsCE> FrzPackingSealedBags_L(FrzPackingSealedBags obj);
        List<FrzIncomePalletRepackingCE> FrzPackingSealedBags_L_Reempaque();
        //GenDefinitionDetailCE getTypePacking(GenDefinitionDetailCE obj);
    }
}
