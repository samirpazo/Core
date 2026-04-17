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

        #region Guardar
        public TicFileFolder TicSunDrive_Save(TicFileFolder obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FdrID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicFileFolder>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicFileFolder>(obj);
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
        #region list folderlist
        public List<TicFileFolderCE> TicFileFolderList(TicFileFolderCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicFileFolderList(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion
        #region list folderdetaillist
        public List<TicFileFolderDetailCE> TicFileFolderDetailList(TicFileFolderDetailCE obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicFileFolderDetailList(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion
        #region list folderdetaillist
        public List<TicFileFolderDetailCE> TicFileFolderDetailListShare(TicFileFolderDetailFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.TicFileFolderDetailListShare(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion
        public List<TicFileFolderDetailPermissions> SaveFDetailPermissions(TicFileFolderDetailPermissionsFilter obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.InformationTechnologyRepository.SaveFDetailPermissions(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }

        #region Guardar Detail
        public TicFileFolderDetail TicFileFolderDetail_Save(TicFileFolderDetail obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FdrID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicFileFolderDetail>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicFileFolderDetail>(obj);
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
        #region Guardar Detail Permissos
        public TicFileFolderDetailPermissions TicFileFolderDetailPermissions_Save(TicFileFolderDetailPermissions obj)
        {
            using (IInformationTechnologyUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FdpID != 0)
                    {
                        uow.InformationTechnologyRepository.Attach<TicFileFolderDetailPermissions>(obj);
                    }
                    else
                    {
                        uow.InformationTechnologyRepository.Add<TicFileFolderDetailPermissions>(obj);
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
