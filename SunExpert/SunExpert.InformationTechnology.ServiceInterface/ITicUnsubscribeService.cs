using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {

        #region Paginacion
        DataTableAdapter TicUnsubscribe_P(DataTableRequest obj);
        #endregion

        #region Guardar
        TicUnsubscribe TicUnsubscribe_Save(TicUnsubscribe obj);
        #endregion

        void TicUnsubscribe_L(TicUnsubscribe obj);
    }
}
