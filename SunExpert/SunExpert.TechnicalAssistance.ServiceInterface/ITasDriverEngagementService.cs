using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region GenPerson
        DataTableAdapter TasDriverEngagement_P(DataTableRequest dt, int Parameter, int Status);

        #endregion


    }
}
