using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        void PrfSampleDamageCultive_save(PrfSampleDamageCultive obj);
        DataTableAdapter PrfSampleDamageCultive_P(DataTableRequest dt);
        List<PrfSampleDamageCultiveCE> PrfSampleDamageCultive_L(int TypeCultive);
    }
}
