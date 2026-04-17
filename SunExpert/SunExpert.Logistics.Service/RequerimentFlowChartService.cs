using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.RepositoryInterface.UoW;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public DataTableAdapter LgsRequirement_FlowChart_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsRequirement_FlowChart_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<LgsOrderPurchaseCE> detailByOrder(LgsOrderPurchaseCE dr)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.detailByOrder(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<LgsOrderOporCE> DetailOporByDoc(LgsOrderOporCE dr)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.DetailOporByDoc(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<LgsOrderOporCE> DetailBillByDoc(LgsOrderOporCE dr)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.DetailBillByDoc(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

    }
}
