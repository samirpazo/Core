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
        #region Turn - paginated
        public DataTableAdapter PrfTurn_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfTurn_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #endregion

        #region Turn - Guardar
        public void PrfTurn_Save(PrfTurn obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrnID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfTurn>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfTurn>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #endregion
        public List<PrfTurnCE> turnexist_List(int typearea)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.turnexist_List(typearea);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        public PrfTurnCE TurnProdutivity_ReceptionFresh(PrfTurnCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.TurnProdutivity_ReceptionFresh(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #region Turn - Listar todos los Turnos activos
        public List<PrfTurnInProcessCE> PrfTurnInProcess_L(byte TypeShip, byte? TypeArea)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfTurnInProcess_L(TypeShip, TypeArea);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion



        public List<PrfTurnCE> FrzCtnActiveTurn(PrfTurnCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.FrzCtnActiveTurn(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        public List<PrfTurnCE> PrfCtnActiveTurn(PrfTurnCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfCtnActiveTurn(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


    }
}
