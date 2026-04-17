using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        DataTableAdapter PrfDiscartDamageCultive_P(DataTableRequest dt);


        List<PrfDiscartDamageCultiveCE> PrfDiscartDamageCultive_L(byte TypeCultive, int RcfID);

        PrfDiscartDamageCultive PrfDiscartDamageCultive_S(PrfDiscartDamageCultive obj);

    }
}
