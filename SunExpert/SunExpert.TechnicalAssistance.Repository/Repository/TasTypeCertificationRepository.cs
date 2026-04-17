using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasSector
        public DataTableAdapter TypeCertification_P(DataTableRequest obj)
        {
            return _DbContext.TasTypeCertificationByPagination(obj);
        }

        #endregion
    }
}
