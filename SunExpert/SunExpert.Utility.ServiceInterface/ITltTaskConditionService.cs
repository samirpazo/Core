using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.Utility.ServiceInterface
{
    public partial interface IUtilityService
    {
        DataTableAdapter TltTaskCondition_P(DataTableRequest obj);
        TltTaskCondition TltTaskCondition_Save(TltTaskCondition obj);
        List<TltTaskConditionCE> TltTaskCondition_L(TltTaskConditionCE obj);
    }
}
