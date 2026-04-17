using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicLicense_P(DataTableRequest dt)
        {
            return _DbContext.TicLicense_P(dt);
        }
        #endregion

    }
}
