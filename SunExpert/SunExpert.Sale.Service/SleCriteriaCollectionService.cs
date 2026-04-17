using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SleCriteriaCollection_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ISaleUoW uow = GetUoWInstance())
                {
                    da = uow.SaleRepository.SleCriteriaCollection_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public SleCriteriaCollection SleCriteriaCollection_Save(SleCriteriaCollection obj)
        {
            SleCriteriaCollection cost = new SleCriteriaCollection();
            using (ISaleUoW uow = GetUoWInstance())
            {
                if (obj.CraID != 0)
                {
                    uow.SaleRepository.Attach<SleCriteriaCollection>(obj);
                }
                else
                {
                    uow.SaleRepository.Add<SleCriteriaCollection>(obj);
                }
                uow.SaveChangesTransaction();
            }
            return cost;
        }

        public List<SleCriteriaAdvanceCE> SleCriteriaAdvance_List()
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.SleCriteriaAdvance_List();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<PrfPackingCustomerCE> PrfPackingCustomer_List(string search)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.PrfPackingCustomer_List(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

    }
}

