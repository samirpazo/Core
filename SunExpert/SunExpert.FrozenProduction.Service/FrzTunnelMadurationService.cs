using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.FrozenProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FrozenProduction.Service
{
    public partial class FrozenProductionService
    {

        #region Paginado
        public DataTableAdapter FrzMadurationTunnel_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzMadurationTunnel_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        #endregion

        #region Tunnel - Save
        public FrzTunnelMaduration FrzMadurationTunnel_Save(FrzTunnelMaduration obj)
        {

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FtmID != 0)
                    {
                        uow.FrozenProductionRepository.Attach<FrzTunnelMaduration>(obj);
                    }
                    else
                    {
                        uow.FrozenProductionRepository.Add<FrzTunnelMaduration>(obj);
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


        #region Listar y todos los tunneles
        public List<FrzTunnelMadurationCE> FrzTunnelMaturation_L(FrzTunnelMaturationFilter obj)
        {
            List<FrzTunnelMadurationCE> list;

            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FrozenProductionRepository.FrzTunnelMaturation_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;

        }
        #endregion

        #region Listar y todos los cámaras
        public List<FrzChamberMadurationCE> FrzChamberMaduration_L(FrzTunnelMaturationFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzChamberMaduration_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Listar y todos los californianos
        public List<FrzCalifornianMadurationCE> FrzCalifornianMaduration_L(FrzTunnelMaturationFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzCalifornianMaduration_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Listar y todos los ambientes
        public List<FrzEnvironmentMadurationCE> FrzEnvironmentMaduration_L(FrzTunnelMaturationFilter obj)
        {
            using (IFrozenProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FrozenProductionRepository.FrzEnvironmentMaduration_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion



    }
}
