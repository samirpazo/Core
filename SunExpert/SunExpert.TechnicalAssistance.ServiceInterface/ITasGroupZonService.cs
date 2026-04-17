using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region Group Zon - Pagination
        DataTableAdapter TasGroupZon_P(DataTableRequest dtr);
        #endregion

        #region Group zon  -Save
        TasGroupZon TasGroupZon_I(TasGroupZon obj);
        #endregion

        List<TasGroupZonCE> TasGroupZon_L(TasGroupZonCE flt);

    }
}
