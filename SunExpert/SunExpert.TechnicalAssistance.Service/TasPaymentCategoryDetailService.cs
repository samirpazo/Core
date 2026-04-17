using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasPaymentDetailCategory_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasPaymentCategoryDetail_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasPaymentCategoryDetail TasPaymentCategoryDetail_Save(TasPaymentCategoryDetail obj)
        {
            TasPaymentCategoryDetail agf = new TasPaymentCategoryDetail();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.CtgID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasPaymentCategoryDetail>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasPaymentCategoryDetail>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public TasPaymentCategoryDetail TasPaymentCategoryDetail_SaveMassive(List<TasPaymentCategoryDetail> objList)
        {
            TasPaymentCategoryDetail agf = new TasPaymentCategoryDetail();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    foreach (var obj in objList)
                    {
                        if (obj.CtgID != 0)
                            uow.TechnicalAssistanceRepository.Attach<TasPaymentCategoryDetail>(obj);
                        else uow.TechnicalAssistanceRepository.Add<TasPaymentCategoryDetail>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }


        public List<TasPaymentCategoryDetailCE> TasPaymentCategoryDetail_List(int CtgID)
        {
            List<TasPaymentCategoryDetailCE> dta = new List<TasPaymentCategoryDetailCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.TechnicalAssistanceRepository.TasPaymentCategoryDetail_List(CtgID);
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return dta;
            }
        }

    }
}
