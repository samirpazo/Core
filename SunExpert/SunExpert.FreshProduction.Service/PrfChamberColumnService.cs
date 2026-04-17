using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    //internal class PrfChamberColumnService
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfChamberColumn_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfChamberColumn_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public void PrfChamberColumn_Save(PrfChamberColumn obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    if (obj.ChcID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfChamberColumn>(obj);
                    }
                    else uow.FreshProductionRepository.Add<PrfChamberColumn>(obj);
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

        public List<PrfChamberColumn> PrfChamberColumn_L(PrfChamberColumn filter)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfChamberColumn_L(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
