using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfTimeCaliber_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTimeCaliber_P(dtr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public PrfTimeCaliber PrfTimeCaliber_Save(PrfTimeCaliber obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TicID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTimeCaliber>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTimeCaliber>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}
