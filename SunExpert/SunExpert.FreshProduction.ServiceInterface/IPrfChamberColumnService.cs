using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    //internal interface IPrfChamberColumnService
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfChamberColumn_P(DataTableRequest dr);
        void PrfChamberColumn_Save(PrfChamberColumn obj);
        List<PrfChamberColumn> PrfChamberColumn_L(PrfChamberColumn filter);
    }
}
