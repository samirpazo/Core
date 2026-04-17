using System.Collections.Generic;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralRepository
    {
        public DataTableAdapter GenPosition_P(DataTableRequest dt)
        {
            return _DbContext.GenPosition_P(dt);
        }

        public List<GenPositionCE> GenPosition_L()
        {
            return _DbContext.GenPosition_L();
        }
    }
}