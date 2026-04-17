using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter TasMaterialReception_P(DataTableRequest dt);
        List<PrfMaterialReceptionCE> PrfMaterialReception_ListByCreateLotProduction(PrfMaterialReceptionCE obj);
    }
}
