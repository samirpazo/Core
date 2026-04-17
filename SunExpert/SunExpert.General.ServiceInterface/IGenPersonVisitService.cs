using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region Paginacion
        DataTableAdapter GenPersonVisit_P(DataTableRequest obj);
        #endregion

        #region Guardar
        GenPersonVisit GenPersonVisit_Save(GenPersonVisit obj);
        #endregion

        #region Guardado Masivo
        void GenPersonVisit_SaveMassive(List<GenPersonVisit> obj);
        #endregion

        #region GenPersonVisit Por Doc y Fecha
        List<GenPersonVisitCE> GenPersonVisit_ByDocAndDate(GenPersonVisitFilter obj);
        #endregion
    }
}
