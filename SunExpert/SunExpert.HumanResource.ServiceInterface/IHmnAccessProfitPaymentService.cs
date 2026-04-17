using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnAccessProfitPayment_P(DataTableRequest dt);
        void HmnAccessProfitPaymentSave(HmnAccessProfitPayment obj);
        void HmnAccessProfitPaymentSaveMassive(List<HmnAccessProfitPayment> obj);
    }
}
