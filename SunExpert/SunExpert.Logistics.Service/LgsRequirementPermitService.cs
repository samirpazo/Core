using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public DataTableAdapter LgsUser_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsUser_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public DataTableAdapter LgsRequirementPermit_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirementPermit_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<LgsRequirementPermitCE> LgsRequirementPermit_ByUser(LgsRequirementPermitCE dr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsRequirementPermit_ByUser(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public void LgsRequirementPermit_Save(LgsRequirementPermit obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.Attach<LgsRequirementPermit>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public void CopyallPermit(int usrID, List<SecUserCE> usrs, int usrUpdate)
        {
            string users = "";

            usrs.All(x =>
            {
                users += x.UsrID + ",";
                return true;
            });

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.CopyallPermit(usrID, users, usrUpdate);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }
        public List<SecUserCE> LgsRequirementPermit_ListUser(LgsRequirementPermitCE obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsRequirementPermit_ListUser(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
