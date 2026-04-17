using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Paginacion
        public DataTableAdapter TicEquipment_P(DataTableRequest dt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipment_P(dt);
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
        public TicEquipment TicEquipment_Save(TicEquipment obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CgeID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicEquipment>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipment>(obj);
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


        #region Listar y buscar
        public List<TicEquipmentCE> TicEquipment_L(TicEquipmentListFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipment_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Historial Asignaciones Equipo
        public List<TicEquipmentHistoryCE> TicEquipment_H(int CgeID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipment_H(CgeID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Dashboard Estadisticas
        public TicDashboardStatistics statistics()
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.statistics();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Buscar solo por serie
        public List<TicEquipmentCE> TicEquipment_BySerie(TicEquipmentListFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipment_BySerie(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Exportar Excel
        public DataTable TicEquipment_Excel(TicEquipmentFilter obj)
        {
            DataTable dt = new DataTable();
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.InformationTechnologyRepository.TicEquipment_Excel(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        #endregion


        #region Detalle Alquiler
        public TicEquipmentRentalCE TicEquipmentRental_Detail(TicEquipmentAccessoryFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentRental_Detail(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Detalle Alquiler
        public TicEquipmentRental TicSaveRental(TicEquipmentRental obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ErID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicEquipmentRental>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentRental>(obj);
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
