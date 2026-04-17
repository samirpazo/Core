using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Filter;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public DataTableAdapter Archivist_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ManagementRepository.Archivist_P(dr);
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
        public List<MngArchivistCE> Archivist_SaveCabecera(MngArchivistFilter obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.Archivist_SaveCabecera(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public List<MngArchivistDetailCE> Archivist_SaveDetail(MngArchivistDetailFilter obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.Archivist_SaveDetail(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public List<MngArchivistDetailCE> Archivist_updateStatuDetail(MngArchivistDetailFilter obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.Archivist_updateStatuDetail(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        public List<MngArchivistDetailCE> Archivist_uploadSap(MngOpdnFilter obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.Archivist_uploadSap(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }

        public List<MngArchivistDetailCE> Archivist_DetailByMrcID(MngArchivistDetailFilter obj)
        {
            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.Archivist_DetailByMrcID(obj);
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
