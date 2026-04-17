using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public void PrfReceptionFreshUnloadStop_Save(PrfReceptionFreshUnloadStop obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RfsID == 0)
                        uow.FreshProductionRepository.Add<PrfReceptionFreshUnloadStop>(obj);
                    else uow.FreshProductionRepository.Attach<PrfReceptionFreshUnloadStop>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
