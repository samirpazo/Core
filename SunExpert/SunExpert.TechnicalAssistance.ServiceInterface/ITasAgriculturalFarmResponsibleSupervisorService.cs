using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasAgriculturalFarmResponsibleSupervisor
        TasAgriculturalFarmResponsibleSupervisor TasAgriculturalFarmResponsibleSupervisor_Save(TasAgriculturalFarmResponsibleSupervisor obj);
        DataTableAdapter TasAgriculturalFarmResponsibleSupervisor_P(DataTableRequest dr);
        List<TasAgriculturalFarmCE> TasSupervisor_ListWithFarms(int? zonId = null, byte? sizeType = null, byte? typePartner = null);
        #endregion
    }
}
