using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCreateTable_P(DataTableRequest dt)
        {
            return _DbContext.FrzCreateTable_P(dt);
        }

        public List<FrzCreateTableCE> FrzTablesLineas_L(FrzCreateTableCE obj)
        {
            return _DbContext.FrzTablesLineas_L(obj);
        }

        #region Lista de mesas en proceso
        public List<FrzCreateTableCE> FrzCreateTable_InProcess(FrzCreateTableFilter fil)
        {
            return _DbContext.FrzCreateTable_InProcess(fil);
        }
        #endregion

    }
}
