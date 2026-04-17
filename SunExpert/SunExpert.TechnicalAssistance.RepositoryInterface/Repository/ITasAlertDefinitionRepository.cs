using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {
        #region TasAlertDefinition
        DataTableAdapter TasAlertDefinition_P(DataTableRequest dr);
        TasAlertDefinition TasAlertDefinition_Get(int aldId);
        bool TasAlertDefinition_IsValidTarget(string tableName, string columnName);
        List<GenObjectAliasCE> TasAlertDefinition_Tables(string search);
        List<GenObjectAliasCE> TasAlertDefinition_Columns(string tableName);
        // Métodos para aliases
        GenObjectAlias TasAlertDefinition_GetAliasByName(string alsAlias, byte typeObject);
        List<GenObjectAlias> TasAlertDefinition_GetAllColumnAliases();
        List<GenObjectAlias> TasAlertDefinition_GetAliasesByTable(string tableName);
        #endregion
    }
}
