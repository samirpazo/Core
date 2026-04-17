using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnPreviousContract_P(DataTableRequest dt);
        void HmnPreviousContract_SaveMassive(List<HmnPreviousContractCE> list);
    }
}
