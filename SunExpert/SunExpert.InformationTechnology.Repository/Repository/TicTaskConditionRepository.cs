using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        public DataTableAdapter TicTaskCondition_P(DataTableRequest dt)
        {
            return _DbContext.TicTaskCondition_P(dt);
        }
        public List<TicTaskConditionCE> TicTaskCondition_L(TicTaskConditionCE obj)
        {
            return _DbContext.TicTaskCondition_L(obj);
        }
    }
}
