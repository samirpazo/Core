using System;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfLotDiscartRework_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLotDiscartRework_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }
    }
}
