using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasCertificationProducer_P(DataTableRequest dt);
    }
}
