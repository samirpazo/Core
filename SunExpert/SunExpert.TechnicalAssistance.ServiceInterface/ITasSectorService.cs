using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasSector
        TasSector TasSector_Save(TasSector obj);
        DataTableAdapter TasSector_P(DataTableRequest dr);
        List<TasSector> Sector_List(string Search);
        #endregion
    }
}
