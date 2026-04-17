using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfDiscartDamageCultive_P(DataTableRequest dt)
        {
            return _DbContext.PrfDiscartDamageCultive_P(dt);
        }


        public List<PrfDiscartDamageCultiveCE> PrfDiscartDamageCultive_L(byte TypeCultive, int RcfID)
        {
            return _DbContext.PrfDiscartDamageCultive_L(TypeCultive, RcfID);
        }

    }
}
