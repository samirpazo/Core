using System;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.InformationTechnology.Service
{
    public partial class InformationTechnologyService
    {

        #region Verificar si tiene permiso para equipo
        public IteEquipmentAssignmentCE IteEquipmentAssignment_EquipmentVerification(IteEquipmentAssignmentCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.IteEquipmentAssignment_EquipmentVerification(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion


        #region Paginacion
        public DataTableAdapter IteEquipmentAssignment_P(DataTableRequest obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.IteEquipmentAssignment_P(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion


        #region Guardar
        public IteEquipmentAssignment IteEquipmentAssignment_Save(IteEquipmentAssignment obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TeaID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<IteEquipmentAssignment>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<IteEquipmentAssignment>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }

                return obj;
            }
        }
        #endregion


        #region Asignar el pegado del Qr
        public void IteEquipmentAssignment_AssignQr(int teaID)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (teaID != 0)
                    {
                        uow.InformationTechnologyRepository.IteEquipmentAssignment_AssignQr(teaID);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion
    }
}
