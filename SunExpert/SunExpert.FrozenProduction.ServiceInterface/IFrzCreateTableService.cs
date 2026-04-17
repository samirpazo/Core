using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzCreateTable FrzCreateTable_Save(FrzCreateTable obj, int NumTable);

        DataTableAdapter FrzCreateTable_P(DataTableRequest dr);

        List<FrzCreateTableCE> FrzTablesLineas_L(FrzCreateTableCE obj);
        FrzCreateTable FrzCreateTable_Save(FrzCreateTable obj);

        void FrzCreateTable_DeleteMassive(List<FrzCreateTable> obj);

        #region Lista de mesas en proceso
        List<FrzCreateTableCE> FrzCreateTable_InProcess(FrzCreateTableFilter fil);
        #endregion


    }
}
