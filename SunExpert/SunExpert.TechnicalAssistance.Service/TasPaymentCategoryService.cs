using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasPaymentCategory_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasPaymentCategory_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasPaymentCategory TasPaymentCategory_Save(TasPaymentCategory obj)
        {
            TasPaymentCategory agf = new TasPaymentCategory();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.CtgID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasPaymentCategory>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasPaymentCategory>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public TasPaymentCategory TasPaymentCategoryByID(int CtgID)
        {

            TasPaymentCategory agf = new TasPaymentCategory();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    agf = uow.TechnicalAssistanceRepository.TasPaymentCategoryByID(CtgID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return agf;
        }

    }
}

