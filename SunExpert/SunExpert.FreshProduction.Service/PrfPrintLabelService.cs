using System;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrintLabel_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    da = uow.FreshProductionRepository.PrintLabel_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }

        public DataTableAdapter ListPrintLabel_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    da = uow.FreshProductionRepository.ListPrintLabel_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
        public PrfPrintLabel PrfPrintLabel_S(PrfPrintLabel obj)
        {
            try
            {
                PrfPrintLabel prl = new PrfPrintLabel();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    if (obj.PrlID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfPrintLabel>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfPrintLabel>(obj);
                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(Logger.LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }

        public string PrfPrintLabel_PL(PrfPrintLabel obj)
        {
            try
            {
                PrfPrintLabel prl = new PrfPrintLabel();


                using (IFreshProductionUoW uow = GetUoWInstance())
                {


                    return obj.Quantity.ToString();
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(Logger.LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }
    }
}
