using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.General.Repository
{
    public partial class GeneralRepository
    {
        public DataTableAdapter GenObjectAlias_P(DataTableRequest dt)
        {
            return _DbContext.GenObjectAlias_P(dt);
        }

        public GenObjectAlias GenObjectAlias_Get(int alsID)
        {
            return _DbContext.GenObjectAlias_Get(alsID);
        }

        public List<GenObjectAliasCE> GenObjectAlias_Tables(string search)
        {
            return _DbContext.GenObjectAlias_Tables(search);
        }

        public List<GenObjectAliasCE> GenObjectAlias_Columns(string tableName, string search)
        {
            return _DbContext.GenObjectAlias_Columns(tableName, search);
        }
    }
}
