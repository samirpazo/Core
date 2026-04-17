using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region Group Zon - Pagination
        public DataTableAdapter TasGroupZon_P(DataTableRequest dtr)
        {
            return _DbContext.TasGroupZon_P(dtr);
        }
        #endregion

        public List<TasGroupZonCE> TasGroupZon_L(TasGroupZonCE flt)
        {
            return _DbContext.TasGroupZon_L(flt);
        }

    }
}
