using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter ProcessLayetteP(DataTableRequest dtr)
        {
            DataTableAdapter da = new DataTableAdapter();
            using (IFreshProductionUoW   uow = GetUoWInstance())
            {
                da = uow.FreshProductionRepository.ProcessLayette_P(dtr);
            }
            return da;
        }
        public void ProcessLayetteS(PrfProcessLayette obj)
        {
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    if (obj.PlyID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfProcessLayette>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfProcessLayette>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
    }
}
