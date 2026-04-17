using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using SunExpert.InformationTechnology.Domain.IRepository;
using SunExpert.Logger;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAssignament_P(DataTableRequest dt)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAssignament_P(dt);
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
        public TicEquipmentAssignament TicEquipmentAssignament_Save(TicEquipmentAssignament obj)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AsgID != 0)
                    {
                        List<TicEquipmentAssignamentDetail> ticEquipmentAssignamentDetails = obj.TicEquipmentAssignamentDetails;
                        obj.TicEquipmentAssignamentDetails = null;
                        uow.InformationTechnologyRepository.Attach(obj);
                        if (ticEquipmentAssignamentDetails != null)
                        {
                            foreach (var item in ticEquipmentAssignamentDetails)
                            {
                                item.AsgID = obj.AsgID;
                                if (item.AsdID == 0)
                                {
                                    uow.InformationTechnologyRepository.Add(item);
                                }
                                else
                                {
                                    uow.InformationTechnologyRepository.Attach(item);
                                }
                            }
                        }
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicEquipmentAssignament>(obj);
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

        #region Buscar por persona
        public TicEquipmentAssignamentCE TicEquipmentAssignament_Search(TicEquipmentAssignamentFilter obj)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAssignament_Search(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Para reporte de cargo
        public DataTable TicEquipmentAsisgnament_DeliveryCharge(TicEquipmentAssignamentFilter fil)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAsisgnament_DeliveryCharge(fil);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Para detalle de reporte de cargo
        public List<TicEquipmentAssignamentDetailCE> TicEquipmentAsisgnamentDetail_DeliveryCharge(TicEquipmentAssignamentDetailFilter fil)
        {
            using (IInformationTechnologyUow uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicEquipmentAsisgnamentDetail_DeliveryCharge(fil);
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
