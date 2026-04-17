using System;
using System.Data;
using SunExpert.Management.Domain;
using SunExpert.Management.Repository;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public MngAccessHistoryCE MngAccessHistoryByPerson(MngAccessHistoryCE obj)
        {
            MngAccessHistoryCE dta = new MngAccessHistoryCE();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngAccessHistoryByPerson(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public DataTable MngAccessHistoryReport(MngAccessHistoryCE obj)
        {
            MngAccessHistoryCE dta = new MngAccessHistoryCE();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ManagementRepository.MngAccessHistoryReport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
