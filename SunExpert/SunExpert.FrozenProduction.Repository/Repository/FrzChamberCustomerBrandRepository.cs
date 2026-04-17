using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzChamberCustomerBrand_P(DataTableRequest dt)
        {
            return _DbContext.FrzChamberCustomerBrand_P(dt);
        }

        public List<FrzChamberCustomerBrandCE> FrzChamberCustomerBrand_L(FrzChamberCustomerBrandCE obj)
        {
            return _DbContext.FrzChamberCustomerBrand_L(obj);
        }
        public List<FrzChamberCustomerBrandCE> ListClientBrans(int cumID, string Search)
        {
            return _DbContext.ListClientBrans(cumID, Search);
        }
    }
}
