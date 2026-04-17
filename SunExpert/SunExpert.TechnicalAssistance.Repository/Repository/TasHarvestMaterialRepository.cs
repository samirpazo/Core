using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasHarvestMaterial
        public DataTableAdapter TasHarvestMaterial_P(DataTableRequest obj)
        {
            return _DbContext.TasHarvestMaterialByPagination(obj);
        }
        public List<TasHarvestMaterialCE> HarvestMaterial_List(int DedValue)
        {
            return _DbContext.HarvestMaterial_List(DedValue);
        }
        #endregion
    }
}
