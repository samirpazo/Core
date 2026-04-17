using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region TasAgriculturalFarmResponsibleCollecting
        DataTableAdapter TasAgriculturalFarmResponsibleCollecting_P(DataTableRequest dr);
        #endregion
    }

}
