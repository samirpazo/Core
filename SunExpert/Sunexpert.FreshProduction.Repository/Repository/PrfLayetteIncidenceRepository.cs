using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfLayetteIncidence_P(DataTableRequest obj)
        {
            return _DbContext.PrfLayetteIncidenceByPagination(obj);
        }
        public List<PrfLayetteIncidenceCE> Layette_List()
        {
            return _DbContext.Layette_List();
        }

        public List<PrfLotProductionFilterCE> LotProduction_List(int status, int LayID)
        {
            return _DbContext.LotProduction_List(status, LayID);
        }

    }
}
