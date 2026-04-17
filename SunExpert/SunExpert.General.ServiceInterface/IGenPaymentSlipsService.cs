using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        List<GenPaymentSlipsCE> GenPaymentSlips_List(string PrsDocumentNumber, int PspReceived);
        GenPaymentSlipsCE GenPaymentSlips_U(GenPaymentSlipsUpdate obj);
    }
}
