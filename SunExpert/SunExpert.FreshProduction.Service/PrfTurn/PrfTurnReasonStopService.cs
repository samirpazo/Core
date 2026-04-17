using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfTurnReasonStopCE> PrfTurnReasonStop_L(int TypeArea, byte TypeShip)
        {

            List<PrfTurnReasonStopCE> list = new List<PrfTurnReasonStopCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurnReasonStop_L(TypeArea, TypeShip);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter PrfTurnReasonStop_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurnReasonStop_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public void PrfTurnReasonStop_Save(PrfTurnReasonStop obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RstID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTurnReasonStop>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTurnReasonStop>(obj);
                    }

                    uow.SaveChangesTransaction();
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
