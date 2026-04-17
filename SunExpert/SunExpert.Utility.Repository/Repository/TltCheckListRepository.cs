using System.Collections.Generic;
using SunExpert.Helper.Plugin;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityRepository
    {
        public DataTableAdapter TltCheckList_P(DataTableRequest dtr)
        {
            return _DbContext.TltCheckList_P(dtr);
        }
    }
}
