using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasCertificationSchedule
        public DataTableAdapter TasCertificationSchedule_P(DataTableRequest dt)
        {
            return _DbContext.TasCertificationSchedule_P(dt);
        }

        public void TasMassCertification(int CsID, int UsrCreateID)
        {
            _DbContext.TasMassCertification(CsID, UsrCreateID);
        }
        #endregion
    }
}
