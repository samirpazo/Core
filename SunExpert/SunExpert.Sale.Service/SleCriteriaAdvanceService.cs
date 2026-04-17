using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SleCriteriaAdvance_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ISaleUoW uow = GetUoWInstance())
                {
                    da = uow.SaleRepository.SleCriteriaAdvance_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public SleCriteriaAdvance SleCriteriaAdvance_Save(SleCriteriaAdvance obj)
        {
            SleCriteriaAdvance cost = new SleCriteriaAdvance();
            using (ISaleUoW uow = GetUoWInstance())
            {
                if (obj.CraID != 0)
                {
                    uow.SaleRepository.Attach<SleCriteriaAdvance>(obj);
                }
                else
                {
                    uow.SaleRepository.Add<SleCriteriaAdvance>(obj);
                }
                uow.SaveChangesTransaction();
            }
            return cost;
        }
        public List<SUN_CRITERCOBRANZACE> SunCobranza_List()
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SaleRepository.SunCobranza_List();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}

