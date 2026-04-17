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

        public DataTableAdapter PrfChamber_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfChamber_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public PrfChamber PrfChamber_S(PrfChamber obj)
        {
            PrfChamber cha = new PrfChamber();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ChaID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfChamber>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfChamber>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return cha;

        }


        public List<PrfChamberCE> PrfChamber_L(PrfChamberCE filter)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    List<PrfChamberCE> list = uow.FreshProductionRepository.PrfChamber_L(filter);
                    return list;
                }

                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #region Camaras posicion de Pallet

        public DataTableAdapter PrfChamberPosition_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfChamberPosition_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public PrfChamberPosition PrfChamberPosition_S(PrfChamberPosition obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ChpID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfChamberPosition>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfChamberPosition>(obj);
                    }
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

        #endregion

        #region obtencion de posiciones
        public List<PrfChamberPositionCE> PrfChamberPosition_L(PrfChamberPositionCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    List<PrfChamberPositionCE> list = uow.FreshProductionRepository.PrfChamberPosition_L(obj);
                    return list;
                }

                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

    }
}
