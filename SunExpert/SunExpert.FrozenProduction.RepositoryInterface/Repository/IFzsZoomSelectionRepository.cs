using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        // inicia codigo edgar
        DataTableAdapter FzsZoomSelection_P(DataTableRequest dr);
        // fin codigo edgar

        List<FrzZoomSelectionCE> FzzZoomSelection_L();


    }
}
