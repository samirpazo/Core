using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        PrfCreateLayette PrfCreateLayette_S(PrfCreateLayette obj);
        List<PrfCreateLayetteCE> PrfLayette_L();
        DataTableAdapter PrfCreateLayette_p(DataTableRequest dr);
        List<PrfRowColumnCoolingCE> PrfLayette_getRowColumnCooling();
        List<PrfCreateLayetteDetailCE> ListPalett(int LayID);
    }
}