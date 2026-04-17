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
        public DataTableAdapter PrfTurnDetail_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurnDetail_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter PrfTurnDetail_P2(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurnDetail_P2(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public void PrfTurndetail_Save(PrfAssignTurnWorKerDetail obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {


                    if (obj.AgdID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfAssignTurnWorKerDetail>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfAssignTurnWorKerDetail>(obj);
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
        public List<GenParameterQRCE> qr_List()
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.qr_List();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        public void PrfAssignTurnWorKerLabe_Save(PrfAssignTurnWorKerLabel obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.AdwID == 0)
                    {
                        uow.FreshProductionRepository.Add<PrfAssignTurnWorKerLabel>(obj);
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

