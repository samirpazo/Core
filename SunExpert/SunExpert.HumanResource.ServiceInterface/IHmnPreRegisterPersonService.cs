using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnPreRegisterPerson HmnPreRegisterPerson_S(HmnPreRegisterPerson obj);
        DataTableAdapter HmnPreRegisterPerson_P(DataTableRequest dt);
    }
}
