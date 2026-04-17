using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region Paginacion
        public DataTableAdapter HmnSchedules_P(DataTableRequest obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnSchedules_P(obj);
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
        public HmnSchedules HmnSchedules_S(HmnSchedules obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SdsID != 0)
                    {
                        List<HmnSchedulesDetail> details = obj.itemsDetail;
                        obj.itemsDetail = null;
                        uow.HumanResourceRepository.Attach(obj);

                        if (details != null)
                        {

                            for (int i = 0; i < details.Count; i++)
                            {

                                if (details[i].SddID != 0)
                                {
                                    uow.HumanResourceRepository.Attach(details[i]);
                                }
                                else
                                {
                                    details[i].SdsID = obj.SdsID;
                                    uow.HumanResourceRepository.Add(details[i]);
                                }
                            }
                        }
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnSchedules>(obj);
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
        public List<HmnSchedules> HmnSchedules_L()
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnSchedules_L();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region getDetailsByID
        public List<HmnScheduleDetailCE> HmnSchedules_getDetailsByID(int SdsID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnSchedules_getDetailsByID(SdsID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region saveDetails
        public HmnSchedulesDetail HmnSchedules_saveDetailsByID(HmnSchedulesDetail obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SddID != 0)
                    {
                        uow.HumanResourceRepository.Attach(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnSchedulesDetail>(obj);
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

        #region deleteDetails
        public bool HmnSchedules_deleteDetailByID(int SddID,int requestID)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    bool rpt = uow.HumanResourceRepository.HmnSchedules_deleteDetailByID(SddID, requestID);
                    return rpt;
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
