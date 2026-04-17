using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicComponent_P(DataTableRequest obj)
        {
            return _DbContext.TicComponent_P(obj);
        }
        #endregion


        #region Listar y buscar
        public List<TicComponentCE> TicComponent_L(TicComponentFilter fil)
        {
            return _DbContext.TicComponent_L(fil);
        }
        #endregion


    }
}
