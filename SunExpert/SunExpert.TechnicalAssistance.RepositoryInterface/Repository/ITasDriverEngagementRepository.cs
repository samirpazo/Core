using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        DataTableAdapter TasDriverEngagement_P(DataTableRequest dt, int Parameter, int Status);


    }
}
