using SunExpert.Helper.Plugin;
using SunExpert.Utility.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityRepository
    {
        
        public DataTableAdapter TltTaskCondition_P(DataTableRequest dt)
        {
            return _DbContext.TltTaskCondition_P(dt);
        }

        public List<TltTaskConditionCE> TltTaskCondition_L(TltTaskConditionCE obj)
        {
            return _DbContext.TltTaskCondition_L(obj);
        }
    }
}
