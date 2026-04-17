using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        //inicia codigo edgar
        public DataTableAdapter FzsZoomSelection_P(DataTableRequest obj)
        {
            return _DbContext.FzsZoomSelectionByPagination(obj);
        }
        //fin codigo edgar


        public List<FrzZoomSelectionCE> FzzZoomSelection_L()
        {
            return _DbContext.FzzZoomSelection_L();
        }
    }
}

