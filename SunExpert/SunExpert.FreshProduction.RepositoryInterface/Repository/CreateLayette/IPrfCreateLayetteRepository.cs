using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        List<PrfCreateLayetteCE> PrfLayette_L();
        List<PrfCreateLayetteDetailCE> ListPalett(int LayID);

        List<PrfRowColumnCoolingCE> PrfLayette_getRowColumnCooling();

        DataTableAdapter PrfCreateLayette_P(DataTableRequest dtr);
    }
}
