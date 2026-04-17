using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.Utility.RepositoryInterface.Repository
{
    public partial interface IUtilityRepository
    {
        DataTableAdapter TltTaskCondition_P(DataTableRequest obj);
        List<TltTaskConditionCE> TltTaskCondition_L(TltTaskConditionCE obj);

    }
}
