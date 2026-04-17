using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasAgriculturalFarmResponsibleSupervisor
        public DataTableAdapter TasAgriculturalFarmResponsibleSupervisor_P(DataTableRequest obj)
        {
            return _DbContext.TasAgriculturalFarmResponsibleSupervisorByPagination(obj);
        }
        public List<TasAgriculturalFarmCE> TasSupervisor_ListWithFarms(int? zonId = null, byte? sizeType = null, byte? typePartner = null)
        {
            return _DbContext.TasSupervisor_ListWithFarms(zonId, sizeType, typePartner);
        }
        #endregion
    }
}
