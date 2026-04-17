using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region TasDriverEngagement
        public DataTableAdapter TasDriverEngagement_P(DataTableRequest dt, int Parameter, int Status)
        {
            return _DbContext.TasDriverEngagement_P(dt, Parameter, Status);
        }
        #endregion


    }
}
