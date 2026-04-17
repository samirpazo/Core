using Sunexpert.FreshProduction.Domain.Customize;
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

        public DataTableAdapter PrfTurnPresentation_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurnPresentation_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public PrfTurnPresentation PrfTurnPresentation_S(PrfTurnPresentation obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrpID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTurnPresentation>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTurnPresentation>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return obj;
        }


        public List<PrfTurnPresentationCE> PrfTurnPresentation_L(int TrnID)
        {
            List<PrfTurnPresentationCE> list = new List<PrfTurnPresentationCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    list = uow.FreshProductionRepository.PrfTurnPresentation_L(TrnID);

                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;
        }


    }
}
