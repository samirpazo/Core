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
        public DataTableAdapter TicEquipmentAccessory_P(DataTableRequest dt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAccessory_P(dt);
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
        public TicEquipmentAccessory TicEquipmentAccessory_Save(TicEquipmentAccessory obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.EayID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicEquipmentAccessory>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentAccessory>(obj);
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


        public List<TicEquipmentAccessoryCE> TicEquipmentAccessory_L(TicEquipmentAccessoryFilter flt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAccessory_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }


        #region Historial
        public List<TicAccessoryAssignmentHistoryCE> TicEquipmentAccessory_H(TicEquipmentAccessoryFilter flt)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAccessory_H(flt);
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
        public bool SaveListHistoryAccessory(List<TicAccessoryAssignmentHistory> list)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var item in list)
                    {
                        if (item.AahcID != 0)
                        {
                            uow.InformationTechnologyRepository.Attach<TicAccessoryAssignmentHistory>(item);
                        }
                        else
                        {
                            uow.InformationTechnologyRepository.Add<TicAccessoryAssignmentHistory>(item);
                        }
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return true;
            }
        }
        #endregion
    }
}
