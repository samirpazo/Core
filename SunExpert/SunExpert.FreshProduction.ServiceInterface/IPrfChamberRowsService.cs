using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    //internal interface IPrfChamberRowsService
    public partial interface IFreshProductionService
    {
        DataTableAdapter PrfChamberRows_P(DataTableRequest dr);
        void PrfChamberRows_Save(PrfChamberRows obj);
        List<PrfChamberRows> PrfChamberRows_L(PrfChamberRows filter);
    }
}
