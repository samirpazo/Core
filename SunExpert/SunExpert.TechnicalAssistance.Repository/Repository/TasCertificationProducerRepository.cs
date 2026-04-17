using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasCertificationProducer
        public DataTableAdapter TasCertificationProducer_P(DataTableRequest dt)
        {
            return _DbContext.TasCertificationProducer_P(dt);
        }
        #endregion
    }
}
