using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfLotDiscartBrix PrfLotDiscartBrix_S(PrfLotDiscartBrix obj)
        {
            PrfLotDiscartBrix ldb = new PrfLotDiscartBrix();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LdbID != 0)
                    {
                        List<PrfLotDiscartBrixDetail> detailbrix = obj.PrfLotDiscartBrixDetails;
                        obj.PrfLotDiscartBrixDetails = null;

                        List<PrfLotDiscartBrixColor> detailcolor = obj.PrfLotDiscartBrixColors;
                        obj.PrfLotDiscartBrixColors = null;

                        uow.FreshProductionRepository.Attach(obj);

                        if (detailbrix != null)
                        {
                            for (int i = 0; i < detailbrix.Count; i++)
                            {
                                detailbrix[i].LdbID = obj.LdbID;
                                uow.FreshProductionRepository.Attach(detailbrix[i]);
                            }
                        }


                        if (detailcolor != null)
                        {
                            for (int i = 0; i < detailcolor.Count; i++)
                            {
                                detailcolor[i].LdbID = obj.LdbID;
                                uow.FreshProductionRepository.Attach<PrfLotDiscartBrixColor>(detailcolor[i]);
                            }
                        }

                        //uow.FreshProductionRepository.Attach<PrfLotDiscartBrix>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfLotDiscartBrix>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return ldb;

        }


        public PrfLotDiscartBrixCE PrfLotDiscartBrix_L(int RcfID)
        {
            PrfLotDiscartBrixCE ldb = new PrfLotDiscartBrixCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    ldb = uow.FreshProductionRepository.PrfLotDiscartBrix_L(RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return ldb;
        }


    }
}
