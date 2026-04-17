using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasAgriculturalFarmResponsibleCollecting
        public DataTableAdapter TasAgriculturalFarmResponsibleCollecting_P(DataTableRequest obj)
        {
            return _DbContext.TasAgriculturalFarmResponsibleCollectingByPagination(obj);
        }
        #endregion
    }
}
