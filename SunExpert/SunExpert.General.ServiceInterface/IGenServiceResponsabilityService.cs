using System.Collections.Generic;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;


namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenServiceResponsability_P(DataTableRequest dtr);
        List<GenServiceResponsability> GenServiceResponsability_L();
        GenServiceResponsability GenServiceResponsability_S(GenServiceResponsability obj);
    }
}
