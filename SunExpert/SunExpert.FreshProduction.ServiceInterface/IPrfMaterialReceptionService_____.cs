using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        DataTableAdapter TasMaterialReception_p(DataTableRequest dr);

        PrfMaterialReception PrfMaterialReception_save(PrfMaterialReception obj);
        List<PrfMaterialReceptionCE> PrfMaterialReception_ListByCreateLotProduction(PrfMaterialReceptionCE obj);
    }


}
