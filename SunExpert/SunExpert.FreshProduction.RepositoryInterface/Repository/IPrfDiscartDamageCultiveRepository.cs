using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {


        DataTableAdapter PrfDiscartDamageCultive_P(DataTableRequest dt);

        List<PrfDiscartDamageCultiveCE> PrfDiscartDamageCultive_L(byte TypeCultive, int RcfID);

    }
}
