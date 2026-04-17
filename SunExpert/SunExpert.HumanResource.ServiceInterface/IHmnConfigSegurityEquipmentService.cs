using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnConfigSegurityEquipment_P(DataTableRequest dtr);
        HmnConfigSegurityEquipment HmnConfigSegurityEquipment_S(HmnConfigSegurityEquipment obj);
        List<HmnConfigSegurityEquipment> HmnConfigSegurityEquipment_L(HmnConfigSegurityEquipment obj);
    }
}
