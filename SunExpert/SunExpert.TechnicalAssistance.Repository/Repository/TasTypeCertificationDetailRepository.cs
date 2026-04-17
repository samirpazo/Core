using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasSector
        public DataTableAdapter TypeCertificationDetail_P(DataTableRequest obj)
        {
            return _DbContext.TasTypeCertificationDetailByPagination(obj);
        }
        #endregion
    }
}
