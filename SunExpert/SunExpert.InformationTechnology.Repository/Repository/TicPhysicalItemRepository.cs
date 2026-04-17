using SunExpert.Helper.Plugin;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicPhysicalItem_P(DataTableRequest dt)
        {
            return _DbContext.TicPhysicalItem_P(dt);
        }
        #endregion

    }
}
