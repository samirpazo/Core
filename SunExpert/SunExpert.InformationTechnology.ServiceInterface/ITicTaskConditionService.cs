using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        DataTableAdapter TicTaskCondition_P(DataTableRequest obj);
        TicTaskCondition TicTaskCondition_Save(TicTaskCondition obj);
        List<TicTaskConditionCE> TicTaskCondition_L(TicTaskConditionCE obj);
    }
}
