using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public List<PrfSupplyingCE> PrfSupplying_L()
        {
            return _DbContext.PrfSupplying_L();
        }

        #region Supplying - Listar Parihuelas pendientes por abastecer
        public List<PrfSupplyingEarringCE> PrfSupplyingEarring_L(PrfSupplyingFilter obj)
        {
            return _DbContext.PrfSupplyingEarring_L(obj);
        }
        #endregion

        public List<PrfSupplyingEarringCE> PrfSupplyingEarringDetail_L(PrfSupplyingFilter obj)
        {
            return _DbContext.PrfSupplyingEarringDetail_L(obj);
        }
    }
}
