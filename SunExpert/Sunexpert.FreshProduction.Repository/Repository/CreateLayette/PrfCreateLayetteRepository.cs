using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Layette
        public List<PrfCreateLayetteCE> PrfLayette_L()
        {
            return _DbContext.PrfLayette_L();
        }
        public List<PrfCreateLayetteDetailCE> ListPalett(int LayID)
        {
            return _DbContext.ListPalett(LayID);
        }

        public DataTableAdapter PrfCreateLayette_P(DataTableRequest dtr)
        {
            return _DbContext.PrfCreateLayette_P(dtr);
        }

        public List<PrfRowColumnCoolingCE> PrfLayette_getRowColumnCooling()
        {
            return _DbContext.PrfLayette_getRowColumnCooling();
        }
        #endregion

    }
}
