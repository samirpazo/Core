using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {

        #region Paginacion
        public DataTableAdapter TicUnsubscribe_P(DataTableRequest dt)
        {
            return _DbContext.TicUnsubscribe_P(dt);
        }
        #endregion

        public void TicUnsubscribe_L(TicUnsubscribe obj)
        {
            _DbContext.TicUnsubscribe_L(obj);
        }
    }
}
