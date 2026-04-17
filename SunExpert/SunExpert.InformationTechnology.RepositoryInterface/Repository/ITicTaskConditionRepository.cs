using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        DataTableAdapter TicTaskCondition_P(DataTableRequest obj);
        List<TicTaskConditionCE> TicTaskCondition_L(TicTaskConditionCE obj);
    }
}
