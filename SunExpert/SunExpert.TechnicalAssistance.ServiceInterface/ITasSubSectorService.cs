using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasSubSector
        TasSubSector TasSubSector_Save(TasSubSector obj);
        DataTableAdapter TasSubSector_P(DataTableRequest dr);
        List<TasSubSector> SubSector_List(int StrID);
        #endregion
    }
}
