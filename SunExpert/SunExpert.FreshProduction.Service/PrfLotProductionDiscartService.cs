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
        public DataTableAdapter PrLotProductionDiscart_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrLotProductionDiscart_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }


        public void PrfLotProductionDiscart_Save(PrfLotProductionDiscart obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    if (obj.DisLprID != 0)
                    {
                        /* if (obj.DetailDiscart != null)
                         {
                             uow.FreshProductionRepository.Attach<PrfDetailaDiscartLpr>(obj.DetailDiscart);
                         }*/

                        uow.FreshProductionRepository.Attach<PrfLotProductionDiscart>(obj);
                    }
                    else uow.FreshProductionRepository.Add<PrfLotProductionDiscart>(obj);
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

        public List<PrfDetailaDiscartLprCE> LotDetailDiscartLpr_List(int Lotediscart)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.LotDetailDiscartLpr_List(Lotediscart);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<PrfLotProduction_LotDiscartCE> PrfLotProduction_LotDiscart_List(int Lotediscart)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfLotProduction_LotDiscart_List(Lotediscart);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}