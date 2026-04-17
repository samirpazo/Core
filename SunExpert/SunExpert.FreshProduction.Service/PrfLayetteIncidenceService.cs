using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfLayetteIncidence_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLayetteIncidence_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        #region Incidence - Save
        public PrfIncidence PrfLayetteIncidence_Save(PrfIncidence obj)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LinID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfIncidence>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfIncidence>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        #endregion
        public List<PrfLayetteIncidenceCE> Layette_List()
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.Layette_List();
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<PrfLotProductionFilterCE> LotProduction_List(int status, int LayID)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.LotProduction_List(status, LayID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }


    }
}
