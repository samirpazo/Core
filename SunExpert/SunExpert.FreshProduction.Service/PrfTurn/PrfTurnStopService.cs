using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfTurnStop_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurnStop_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public PrfTurnStop PrfTurnStop_Save(PrfTurnStop obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.StoID != 0)
                    {
                        if (obj.StoStatus == 1)
                        {
                            obj.StoEndDate = DateTime.Now;
                        }
                        uow.FreshProductionRepository.Attach<PrfTurnStop>(obj);
                    }
                    else
                    {
                        if (obj.StoStatus == 1)
                        {
                            obj.StoBeginDate = DateTime.Now;
                            obj.StoEndDate = null;
                        }
                        uow.FreshProductionRepository.Add<PrfTurnStop>(obj);

                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

    }
}
