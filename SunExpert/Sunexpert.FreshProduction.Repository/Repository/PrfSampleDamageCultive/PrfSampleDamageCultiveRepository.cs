using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfSampleDamageCultive_P(DataTableRequest dt)
        {
            return _DbContext.PrfSampleDamageCultive_P(dt);
        }
        public List<PrfSampleDamageCultiveCE> PrfSampleDamageCultive_L(int TypeCultive)
        {
            return _DbContext.PrfSampleDamageCultive_L(TypeCultive);
        }
    }
}
