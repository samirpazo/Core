using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnAccessRestriction_P(DataTableRequest dt);
        void HmnAccessRestriction_Save(HmnAccessRestriction obj);
    }
}
