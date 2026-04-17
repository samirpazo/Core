using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Paginacion
        public DataTableAdapter HmnBiometricEquipment_P(DataTableRequest obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnBiometricEquipment_P(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Guardar
        public HmnBiometricEquipment HmnBiometricEquipment_Save(HmnBiometricEquipment obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.BieID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnBiometricEquipment>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnBiometricEquipment>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        #endregion

        #region Listar
        public List<HmnBiometricEquipment> HmnBiometricEquipment_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnBiometricEquipment_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        #region Listar biometricos para un trabajador
        public List<HmnBiometricEquipment> HmnBiometricEquipment_BiometricForWkr(int WkrID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnBiometricEquipment_BiometricForWkr(WkrID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Obtener Conexion
        public HmnBiometricEquipment HmnBiometricEquipment_UrsConnect(int usrConnect)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnBiometricEquipment_UrsConnect(usrConnect);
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
