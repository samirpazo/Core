using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfIncidenceContainer_P(DataTableRequest obj)
        {
            return _DbContext.PrfIncidenceContainerByPagination(obj);
        }
        public List<PrfContainer> Container_List()
        {
            return _DbContext.Container_List();
        }


    }
}
