using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        #region TasAlertDefinition
        DataTableAdapter TasAlertDefinition_P(DataTableRequest dr);
        TasAlertDefinition TasAlertDefinition_S(TasAlertDefinition obj);
        TasAlertDefinition TasAlertDefinition_Get(int aldId);
        bool TasAlertDefinition_Validate(string formula);
        object TasAlertDefinition_Evaluate(string formula, string val);
        object TasAlertDefinition_EvaluateMap(IDictionary<string, string> values, string formula);
        List<GenObjectAliasCE> TasAlertDefinition_Tables(string search);
        List<GenObjectAliasCE> TasAlertDefinition_Columns(string tableName);
        #endregion
    }
}
