using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasAgriculturalFarmResponsibleCollecting
        TasAgriculturalFarmResponsibleCollecting TasAgriculturalFarmResponsibleCollecting_Save(TasAgriculturalFarmResponsibleCollecting obj);
        DataTableAdapter TasAgriculturalFarmResponsibleCollecting_P(DataTableRequest dr);
        #endregion
    }
}
