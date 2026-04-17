using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfLotProductionFilterCE> PrfLotProductionByFilter(DataTableRequest dt)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProductionByFilter(dt);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public DataTableAdapter PrLotProduction_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrLotProduction_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<PrfBoardingScheduleCE> BoardingSchedule_List()
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.BoardingSchedule_List();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public List<PrfMaterialReceptionCE> MaterialReceptionList_List(string MarNumberReferralGuide)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.MaterialReceptionList_List(MarNumberReferralGuide);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public List<PrfMaterialReceptionCE> LotDetailList_List(int lote)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.LotDetailList_List(lote);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public void PrfLotProduction_Save(PrfLotProduction obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    if (obj.LprID != 0)
                    {
                        if (obj.DetailsLotProduction != null)
                        {
                            uow.FreshProductionRepository.Attach<PrfLotProductionDetail>(obj.DetailsLotProduction);
                        }

                        uow.FreshProductionRepository.Attach<PrfLotProduction>(obj);
                    }
                    else uow.FreshProductionRepository.Add<PrfLotProduction>(obj);
                    uow.SaveChanges();
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
