using System.Collections.Generic;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenProfession_P(DataTableRequest dr);
        void GenProfession_Save(GenProfession obj);

        List<GenProfession> GenProfessionList(GenProfessionFilter obj);
    }
}
