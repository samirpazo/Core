using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;


namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter ActivityArea_P(DataTableRequest obj)
        {
            return _DbContext.ActivityArea_P(obj);
        }

        public List<PrfActivityAreaCE> ActivityArea_List(byte TypeShip, int typearea)
        {
            return _DbContext.ActivityArea_List(TypeShip, typearea);
        }

    }
}


