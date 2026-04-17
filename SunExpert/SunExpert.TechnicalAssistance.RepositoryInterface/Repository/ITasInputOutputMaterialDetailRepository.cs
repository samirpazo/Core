using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasInputOutputMaterialDetail_P(DataTableRequest dt);
    }
}
