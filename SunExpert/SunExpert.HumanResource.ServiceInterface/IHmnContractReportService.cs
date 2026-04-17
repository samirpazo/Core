using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnAgreement_PR(DataTableRequest obj);
        List<HmnContractReportUnloadExcelCE> HmnAgreement_LR(HmnContractReportFilter obj);
    }
}
