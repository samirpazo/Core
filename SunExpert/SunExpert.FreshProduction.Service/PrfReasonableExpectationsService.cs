using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfReasonableExpectations_P(DataTableRequest dtr)
        {
            DataTableAdapter da = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                da = uow.FreshProductionRepository.PrfReasonableExpectations_P(dtr);
            }
            return da;
        }

        public PrfReasonableExpectations PrfReasonableExpectations_S(PrfReasonableExpectations obj)
        {
            PrfReasonableExpectations rex = new PrfReasonableExpectations();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RexID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfReasonableExpectations>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfReasonableExpectations>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return rex;
            }
        }

    }
}
