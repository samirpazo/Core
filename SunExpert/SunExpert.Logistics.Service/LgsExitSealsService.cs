using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.RepositoryInterface.UoW;
using System;
using System.Data;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public DataTableAdapter LgsExitSeals_P(DataTableRequest dtr)
        {
            try
            {
                using (ILogisticsUoW uow = GetUoWInstance())
                {
                    var answer = uow.LogisticsRepository.LgsExitSeals_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public LgsExitSeals LgsExitSeals_S(LgsExitSeals obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SlsID != 0)
                    {
                        uow.LogisticsRepository.Attach<LgsExitSeals>(obj);
                    }
                    else
                    {
                        uow.LogisticsRepository.Add<LgsExitSeals>(obj);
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
        public DataTable LgsExitSeals_Excel(LgsExitSealsFilter obj)
        {
            DataTable dt = new DataTable();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.LogisticsRepository.LgsExitSeals_Excel(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
    }
}
