using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfCreatePallet_P(DataTableRequest dtr)
        {
            DataTableAdapter da = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                da = uow.FreshProductionRepository.PrfCreatePallet_P(dtr);
            }
            return da;
        }
    }
}
