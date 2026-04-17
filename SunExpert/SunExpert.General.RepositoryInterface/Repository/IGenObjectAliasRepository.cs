using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.RepositoryInterface
{
    public partial interface IGeneralRepository
    {       
        #region GenObjectAlias (general alias module)
        DataTableAdapter GenObjectAlias_P(DataTableRequest dt);
        GenObjectAlias GenObjectAlias_Get(int alsID);
        List<GenObjectAliasCE> GenObjectAlias_Tables(string search);
        List<GenObjectAliasCE> GenObjectAlias_Columns(string tableName, string search);
        #endregion
    }
}
