using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnCardByPagination(DataTableRequest dt, HmnCardCE obj);
        List<HmnCard> HmnCardSave(List<HmnCard> obj);
    }
}
