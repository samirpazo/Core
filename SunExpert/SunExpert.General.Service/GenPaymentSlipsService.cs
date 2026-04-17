using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public List<GenPaymentSlipsCE> GenPaymentSlips_List(string PrsDocumentNumber, int PspReceived)
        {
            List<GenPaymentSlipsCE> dta = new List<GenPaymentSlipsCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPaymentSlips_List(PrsDocumentNumber, PspReceived);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        
        public GenPaymentSlipsCE GenPaymentSlips_U(GenPaymentSlipsUpdate obj)
        {
            GenPaymentSlipsCE dta = new GenPaymentSlipsCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPaymentSlips_U(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
    }
}
