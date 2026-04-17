using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region Tank - Lista de Canastillas formadas
        public List<PrfTankLayetteCE> PrfTankLayette_S(PrfTankFilter obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfTankLayette_S(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Tank -listar todas las canastillas asignadas a un tanque
        public List<PrfTankDetailCE> PrfTankDetail_S(int TnkID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfTankDetail_S(TnkID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        #endregion

        #region Tank - Listar todos los tanques
        public List<PrfTankCE> PrfTank_L(string typeDestinyName)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfTank_L(typeDestinyName);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Tank - Save
        public PrfTank PrfTank_Save(PrfTank obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.TnkID != 0)
                    {
                        if (obj.TnkState == 1)
                        {
                            List<PrfTankDetail> details = obj.itemsDetail;
                            obj.itemsDetail = null;
                            uow.FreshProductionRepository.Attach(obj);

                            if (details != null)
                            {
                                for (int i = 0; i < details.Count; i++)
                                {
                                    details[i].TnkID = obj.TnkID;
                                    uow.FreshProductionRepository.Attach(details[i]);
                                }
                            }
                        }
                        else
                        {
                            uow.FreshProductionRepository.Attach<PrfTank>(obj);

                        }

                    }
                    else
                    {

                        uow.FreshProductionRepository.Add<PrfTank>(obj);

                    }
                    uow.SaveChangesTransaction();


                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion
    }
}
