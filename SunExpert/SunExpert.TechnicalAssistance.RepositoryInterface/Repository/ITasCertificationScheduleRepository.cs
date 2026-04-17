using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        DataTableAdapter TasCertificationSchedule_P(DataTableRequest dt);


        void TasMassCertification(int CsID, int UsrCreateID);

    }






}
