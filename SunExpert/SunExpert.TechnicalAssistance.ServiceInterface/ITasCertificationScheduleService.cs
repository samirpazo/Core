using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region TasCertificationSchedule
        TasCertificationSchedule TasCertificationSchedule_Save(TasCertificationSchedule obj);

        DataTableAdapter TasCertificationSchedule_P(DataTableRequest dt);

        void TasMassCertification(int CsID, int UsrCreateID);
        #endregion
    }
}
