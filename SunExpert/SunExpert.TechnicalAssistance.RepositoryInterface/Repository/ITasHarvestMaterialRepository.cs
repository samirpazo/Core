using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region TasHarvestMaterial
        DataTableAdapter TasHarvestMaterial_P(DataTableRequest dr);
        //    TasHarvestMaterial TasHarvestMaterial_Save(TasHarvestMaterial obj);
        List<TasHarvestMaterialCE> HarvestMaterial_List(int DedValue);
        #endregion




    }
}
