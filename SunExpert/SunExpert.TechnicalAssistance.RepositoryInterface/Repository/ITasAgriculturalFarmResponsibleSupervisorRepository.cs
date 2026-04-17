using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region TasAgriculturalFarmResponsibleSupervisor
        DataTableAdapter TasAgriculturalFarmResponsibleSupervisor_P(DataTableRequest dr);
        List<TasAgriculturalFarmCE> TasSupervisor_ListWithFarms(int? zonId = null, byte? sizeType = null, byte? typePartner = null);
        #endregion
    }
}
