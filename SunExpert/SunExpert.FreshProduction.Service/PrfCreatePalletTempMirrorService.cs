using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    //class PrfCreatePalletTempMirrorService
    public partial class FreshProductionService
    {
        public PrfFsmaChange prfCreatePalletTempMirror_S(PrfFsmaChange obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //if (obj.PtmID != 0)
                    //{
                    //    uow.FreshProductionRepository.Attach(obj);
                    ////}
                    //else
                    //{
                    uow.FreshProductionRepository.Add(obj);
                    //}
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

        public List<PrfCreatePalletTempMirrorListCE> PrfCreatePalletTempMirrorList(PrfCreatePalletTempMirrorListCE obj)
        {
            List<PrfCreatePalletTempMirrorListCE> list = new List<PrfCreatePalletTempMirrorListCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //if (obj.PtmID != 0)
                    //{
                    //    uow.FreshProductionRepository.Attach(obj);
                    ////}
                    //else
                    //{
                    list = uow.FreshProductionRepository.PrfCreatePalletTempMirrorList(obj);
                    //}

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
