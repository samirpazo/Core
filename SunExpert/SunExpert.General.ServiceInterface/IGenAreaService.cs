using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region GenArea
        DataTableAdapter GenArea_P(DataTableRequest dt);
        void GenArea_Save(GenArea obj);
        List<GenAreaCE> GenArea_List(byte TypeArea, string Search);
        DataTable GenArea_R(GenAreaCE obj);

        DataTable GenArea_SaveMassive(GenAreaCE obj);
        #endregion
    }
}
