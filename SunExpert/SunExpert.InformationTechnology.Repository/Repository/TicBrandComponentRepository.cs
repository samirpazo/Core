using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicBrandComponent_P(DataTableRequest dt)
        {
            return _DbContext.TicBrandComponent_P(dt);
        }
        #endregion

        #region Listar y buscar
        public List<TicBrandComponentCE> TicBrandComponent_L(TicBrandComponentFilter fil)
        {
            return _DbContext.TicBrandComponent_L(fil);
        }
        #endregion

    }
}
