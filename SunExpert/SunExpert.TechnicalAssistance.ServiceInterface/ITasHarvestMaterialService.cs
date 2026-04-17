using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasHarvestMaterial
        DataTableAdapter TasHarvestMaterial_P(DataTableRequest dr);

        TasHarvestMaterial TasHarvestMaterial_Save(TasHarvestMaterial obj);
        List<TasHarvestMaterialCE> HarvestMaterial_List(int DedValue);
        #endregion
    }
}
