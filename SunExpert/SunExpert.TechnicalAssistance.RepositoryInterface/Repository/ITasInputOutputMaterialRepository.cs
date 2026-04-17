using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasInputOutputMaterial_P(DataTableRequest dt);
    }
}
