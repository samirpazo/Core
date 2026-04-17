using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzCreateTable_P(DataTableRequest dt);

        List<FrzCreateTableCE> FrzTablesLineas_L(FrzCreateTableCE obj);

        #region Lista de mesas en proceso
        List<FrzCreateTableCE> FrzCreateTable_InProcess(FrzCreateTableFilter fil);
        #endregion

    }
}
