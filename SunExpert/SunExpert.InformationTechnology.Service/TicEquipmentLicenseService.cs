using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentLicense_P(DataTableRequest dt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentLicense_P(dt);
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
        public TicEquipmentLicense TicEquipmentLicense_Save(TicEquipmentLicense obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TelID != 0)
                    {

                        var TicLicenseHistories = obj.TicLicenseHistories; // Guardar hijos en variables temporales
                        obj.TicLicenseHistories = null;  // Desconectar hijos para que EF no intente relacionarlos en Attach
                        //uow.InformationTechnologyRepository.Attach<TicEquipmentLicense>(obj); // Attach una sola vez el padre
                        uow.InformationTechnologyRepository.Attach<TicEquipmentLicense>(obj);

                        if (TicLicenseHistories != null)
                        {
                            foreach (var item in TicLicenseHistories)
                            {
                                //item.TelID = obj.TelID;
                                if (item.TlhID != 0)
                                    uow.InformationTechnologyRepository.Attach<TicLicenseHistory>(item);
                                else
                                    uow.InformationTechnologyRepository.Add<TicLicenseHistory>(item);
                            }
                        }
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentLicense>(obj);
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

        #region Licencias Disponibles
        public List<TicLicenceAvailableCE> TicLicenceAvailableCE(TicEquipmentLicenseFilter flt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicLicenceAvailableCE(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Listar Historial Asignaciones Licencia
        public List<TicLicenseHistoryCE> TicLicenseHistoryCE_L(TicEquipmentLicenseFilter flt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicLicenseHistoryCE_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region SaveHistoryLicense -> Actualiza o Agrega Licencia al Historial
        public TicLicenseHistory SaveHistoryLicense(TicLicenseHistory obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TelID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicLicenseHistory>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicLicenseHistory>(obj);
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
    }
}
