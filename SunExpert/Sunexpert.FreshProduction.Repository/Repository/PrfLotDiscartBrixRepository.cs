using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public PrfLotDiscartBrixCE PrfLotDiscartBrix_L(int RcfID)
        {
            return _DbContext.PrfLotDiscartBrix_L(RcfID);
        }

    }
}
