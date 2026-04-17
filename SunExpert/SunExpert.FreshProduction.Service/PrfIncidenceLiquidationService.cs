using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;


namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfIncidenceLiquidation_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfIncidenceLiquidation_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public PrfIncidenceLiquidation PrfIncidenceLiquidation_Save(PrfIncidenceLiquidation obj)
        {
            PrfIncidenceLiquidation agf = new PrfIncidenceLiquidation();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.InlID != 0)
                        uow.FreshProductionRepository.Attach<PrfIncidenceLiquidation>(obj);
                    else uow.FreshProductionRepository.Add<PrfIncidenceLiquidation>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public List<PrfLiquidationOV> Liquidation_List()
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.Liquidation_List();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }




    }
}

