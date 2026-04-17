using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {//IHmnReasonForLivelihoodService
        void HmnGang_S(Hmnquadrille obj);
        DataTableAdapter HmnGang_P(DataTableRequest dt);
        List<Hmnquadrille> HmnGang_List(HmnquadrilleFilter obj);
    }
}
