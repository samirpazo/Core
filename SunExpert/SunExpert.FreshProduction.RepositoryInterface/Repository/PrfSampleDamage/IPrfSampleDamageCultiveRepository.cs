using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfSampleDamageCultive_P(DataTableRequest dt);
        List<PrfSampleDamageCultiveCE> PrfSampleDamageCultive_L(int TypeCultive);
    }
}
