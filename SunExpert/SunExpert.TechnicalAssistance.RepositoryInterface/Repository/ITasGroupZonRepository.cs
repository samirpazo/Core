using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region Group Zon - Pagination
        DataTableAdapter TasGroupZon_P(DataTableRequest dtr);
        #endregion

        List<TasGroupZonCE> TasGroupZon_L(TasGroupZonCE flt);
    }
}
