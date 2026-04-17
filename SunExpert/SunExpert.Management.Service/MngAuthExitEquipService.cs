using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public DataTableAdapter MngAuthExitEquip_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.MngAuthExitEquip_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #region Guardar
        public MngAuthorizedExitEquipment MngAuthExitEquip_Save(MngAuthorizedExitEquipment obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AtqID != 0)
                    {
                        uow.ManagementRepository.Attach<MngAuthorizedExitEquipment>(obj);
                    }
                    else
                    {
                        uow.ManagementRepository.Add<MngAuthorizedExitEquipment>(obj);
                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
        public List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_List(MngAuthorizedExitEquipmentCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngAuthExitEquip_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_ListPDF(MngAuthorizedExitEquipmentCE obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngAuthExitEquip_ListPDF(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
    }
}
