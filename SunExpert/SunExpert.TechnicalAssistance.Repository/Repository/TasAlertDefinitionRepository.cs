using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public DataTableAdapter TasAlertDefinition_P(DataTableRequest dt)
        {
            return _DbContext.TasAlertDefinition_P(dt);
        }

        public TasAlertDefinition TasAlertDefinition_Get(int aldId)
        {
            return _DbContext.TasAlertDefinition_Get(aldId);
        }

        public List<GenObjectAliasCE> TasAlertDefinition_Tables(string search)
        {
            return _DbContext.TasAlertDefinition_Tables(search);
        }

        public List<GenObjectAliasCE> TasAlertDefinition_Columns(string tableName)
        {
            return _DbContext.TasAlertDefinition_Columns(tableName);
        }

        public bool TasAlertDefinition_IsValidTarget(string tableName, string columnName)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(columnName)) return false;
            var tables = TasAlertDefinition_Tables("");
            if (!tables.Any(t => string.Equals(t.AlsNameObj, tableName, StringComparison.OrdinalIgnoreCase)))
                return false;
            var cols = TasAlertDefinition_Columns(tableName);
            return cols.Any(c => string.Equals(c.AlsNameObj, columnName, StringComparison.OrdinalIgnoreCase));
        }

        // Métodos para aliases
        public GenObjectAlias TasAlertDefinition_GetAliasByName(string alsAlias, byte typeObject)
        {
            return _DbContext.TasAlertDefinition_GetAliasByName(alsAlias, typeObject);
        }

        public List<GenObjectAlias> TasAlertDefinition_GetAllColumnAliases()
        {
            return _DbContext.TasAlertDefinition_GetAllColumnAliases();
        }

        public List<GenObjectAlias> TasAlertDefinition_GetAliasesByTable(string tableName)
        {
            return _DbContext.TasAlertDefinition_GetAliasesByTable(tableName);
        }
    }

}
