using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using SunExpert.Logistics.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {

        #region Obtener la lista de 
        public int LgsOrderPurchase_VerifyUserLogistic(int UsrCreateID)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsOrderPurchase_VerifyUserLogistic(UsrCreateID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

        }
        #endregion

        public void LgsSupplier_Save(LgsSupplier obj)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.LogisticsRepository.Attach<LgsSupplier>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTableAdapter LgsSupplier_PG(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsSupplier_PG(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        //SAP
        public DataTableAdapter LgsSupplier_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.LogisticsRepository.LgsSupplier_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<SupplierContactCE> LgsSupplierContact_L(String SupID)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsSupplierContact_L(SupID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<SupplierCE> LgsSupplier_search(String SupID)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsSupplier_search(SupID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<SupplierCE> LgsSupplier_ByRuc(LgsSupplierFilter flt)
        {

            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsSupplier_ByRuc(flt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
