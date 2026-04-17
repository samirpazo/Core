using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {//IHmnReasonForLivelihoodService
        HmnReasonForLivelihood HmnReasonForLivelihood_S(HmnReasonForLivelihood obj);
        DataTableAdapter HmnReasonForLivelihood_P(DataTableRequest dt);
        List<HmnReasonForLivelihoodCE> HmnReasonForLivelihood_L(byte typeAdmonition);
    }
}
