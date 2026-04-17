using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzPackingSealedBags> FrzPackingSealedBags_Save(List<FrzPackingSealedBags> obj);

        DataTableAdapter FrzPackingSealedBags_P(DataTableRequest dr);

        List<FrzPackingSealedBagsCE> FrzPackingSealedBags_L(FrzPackingSealedBags obj);
        List<FrzIncomePalletRepackingCE> FrzPackingSealedBags_L_Reempaque();
        //GenDefinitionDetailCE getTypePacking(GenDefinitionDetailCE obj);
        //List<FrzIncomePalletRepackingCE> FrzPackingSealedBags_SaveReempaque(List<FrzIncomePalletRepackingCE> obj);
    }
}
