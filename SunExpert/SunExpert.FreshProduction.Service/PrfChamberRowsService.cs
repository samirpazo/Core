using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    //public class PrfChamberRowsService
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfChamberRows_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfChamberRows_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public void PrfChamberRows_Save(PrfChamberRows obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    if (obj.ChrID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfChamberRows>(obj);
                    }
                    else uow.FreshProductionRepository.Add<PrfChamberRows>(obj);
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

        public List<PrfChamberRows> PrfChamberRows_L(PrfChamberRows filter)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfChamberRows_L(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
