using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfDiscartDamageCultive_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfDiscartDamageCultive_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public List<PrfDiscartDamageCultiveCE> PrfDiscartDamageCultive_L(byte TypeCultive, int RcfID)
        {
            List<PrfDiscartDamageCultiveCE> list = new List<PrfDiscartDamageCultiveCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfDiscartDamageCultive_L(TypeCultive, RcfID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public PrfDiscartDamageCultive PrfDiscartDamageCultive_S(PrfDiscartDamageCultive obj)
        {
            PrfDiscartDamageCultive ddc = new PrfDiscartDamageCultive();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DdcID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfDiscartDamageCultive>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfDiscartDamageCultive>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return ddc;
        }

    }
}
