using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzZoomSelection FzsZoomSelection_Save(FrzZoomSelection obj);
        DataTableAdapter FzsZoomSelection_P(DataTableRequest dr);

        List<FrzZoomSelectionCE> FzzZoomSelection_L();
    }
}
