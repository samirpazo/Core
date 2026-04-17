using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        #region guardar liberacion
        public LgsRequirementDetailReleased LgsRequirementDetailReleased_Save(LgsRequirementDetailReleased obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.RdrID != 0)
                    {
                        uow.LogisticsRepository.Attach<LgsRequirementDetailReleased>(obj);
                    }
                    else
                    {
                        uow.LogisticsRepository.Add<LgsRequirementDetailReleased>(obj);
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


        public void LgsRequirementDetail_Save(List<LgsRequirementDetail> dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.Attach<LgsRequirementDetail>(dr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter LgsRequirementDetail_Authorize(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirementDetail_Authorize(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public DataTable LgsRequirementAuthorizeReport(LgsRequirementDetailCE dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsRequirementAuthorizeReport(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<LgsRequirementDetailCE> LgsRequirementDetail_ByReq(LgsRequirementCE dr)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsRequirementDetail_ByReq(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTableAdapter LgsRequirementDetail_Pagination(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirementDetail_Pagination(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
    }
}
