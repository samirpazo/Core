using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public PrfDetailWeighedByBatch PrfDetailWeighedByBatch_save(PrfDetailWeighedByBatch obj)
        {
            PrfDetailWeighedByBatch mrs = new PrfDetailWeighedByBatch();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.DwbID != 0)

                        uow.FreshProductionRepository.Attach<PrfDetailWeighedByBatch>(obj);

                    else uow.FreshProductionRepository.Add<PrfDetailWeighedByBatch>(obj);



                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return mrs;
            }
        }


        public DataTableAdapter PrfDetailWeighedByBatch_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfDetailWeighedByBatch_P(dr);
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
