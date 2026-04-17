using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.DTO;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region TasAlertDefinition

        public DataTableAdapter TasAlertDefinition_P(DataTableRequest dr)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasAlertDefinition_P(dr);
            }
        }
        public TasAlertDefinition TasAlertDefinition_S(TasAlertDefinition obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    if (obj.TypeCondition == 0)
                    {
                        if (string.IsNullOrWhiteSpace(obj.AldFormula))
                        {
                            throw new ArgumentException("La fórmula personalizada no puede estar vacía.");
                        }

                        // Validar con NCalc que la fórmula sea válida y retorne 0/1
                        var evaluator = new FormulaEvaluator();
                            //replace . to _
                        string formulaToValidate = obj.AldFormula.Replace(".", "_");

                        var validation = evaluator.ValidateFormula(formulaToValidate);

                        if (!validation.IsValid)
                        {
                            throw new ArgumentException($"Fórmula inválida: {validation.Error}");
                        }

                        // ===================================
                        // FIX: Materializar en memoria ANTES de guardar
                        // ===================================
                        // Obtener todos los aliases de columnas desde DB y materializar inmediatamente
                        var aliasesFromDb = uow.TechnicalAssistanceRepository.TasAlertDefinition_GetAllColumnAliases();

                        // CRÍTICO: Materializar a List para cerrar el DataReader
                        var aliasesList = aliasesFromDb?.ToList() ?? new List<SunExpert.General.Domain.Entity.GenObjectAlias>();

                        // Construir diccionario: alias → (tabla, columna)
                        var aliasMappings = new Dictionary<string, (string Table, string Column)>(StringComparer.OrdinalIgnoreCase);

                        foreach (var alias in aliasesList)
                        {
                            if (!string.IsNullOrEmpty(alias.AlsAlias) &&
                                !string.IsNullOrEmpty(alias.AlsTableName) &&
                                !string.IsNullOrEmpty(alias.AlsNameObj))
                            {
                                aliasMappings[alias.AlsAlias] = (alias.AlsTableName, alias.AlsNameObj);
                            }
                        }

                        System.Diagnostics.Debug.WriteLine("=== ALIAS MAPPINGS ===");
                        foreach (var kvp in aliasMappings)
                        {
                            System.Diagnostics.Debug.WriteLine($"Alias: '{kvp.Key}' → Tabla: '{kvp.Value.Table}', Columna: '{kvp.Value.Column}'");
                        }
                        System.Diagnostics.Debug.WriteLine($"Fórmula ANTES: {obj.AldFormula}");

                        // Generar SQL con nombres físicos
                        obj.AldFormulaSql = evaluator.GenerateSql(obj.AldFormula, aliasMappings);

                        System.Diagnostics.Debug.WriteLine($"Fórmula SQL DESPUÉS: {obj.AldFormulaSql}");
                    }
                    else
                    {
                        // ===================================
                        // TypeCondition != 0: OPERADOR SIMPLE
                        // ===================================

                        if (string.IsNullOrWhiteSpace(obj.AldRelatedTable) ||
                            string.IsNullOrWhiteSpace(obj.AldRelatedField) ||
                            string.IsNullOrWhiteSpace(obj.AldValue))
                        {
                            throw new ArgumentException("La tabla, campo y valor son requeridos para condiciones simples.");
                        }

                        // Obtener operador desde TypeCondition
                        string operatorSymbol = GetOperatorSymbol(obj.TypeCondition ?? 0);

                        if (string.IsNullOrEmpty(operatorSymbol))
                        {
                            throw new ArgumentException("TypeCondition inválido.");
                        }

                        // Construir fórmula con nombres físicos y espacios: "TasVisitPerformedApplication.PapLiterWater > 30"
                        obj.AldFormula = $"{obj.AldRelatedTable}.{obj.AldRelatedField} {operatorSymbol} {obj.AldValue}";

                        // SQL directo (sin CASE WHEN innecesario)
                        obj.AldFormulaSql = obj.AldFormula;
                    }

                    // ===================================
                    // GUARDAR EN BASE DE DATOS
                    // ===================================
                    if (obj.AldID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasAlertDefinition>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasAlertDefinition>(obj);
                    }

                    uow.SaveChanges();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public TasAlertDefinition TasAlertDefinition_Get(int aldId)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasAlertDefinition_Get(aldId);
            }
        }

        // Validación/Evaluación con NCalc
        public bool TasAlertDefinition_Validate(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula)) return false;
            try
            {
                var evaluator = new FormulaEvaluator();
                var validation = evaluator.ValidateFormula(formula);

                return validation.IsValid;
            }
            catch
            {
                return false;
            }
        }

        public object TasAlertDefinition_Evaluate(string formula, string val)
        {
            if (string.IsNullOrWhiteSpace(formula)) throw new ArgumentException("Fórmula vacía");
            var evaluator = new FormulaEvaluator();
            var parameters = new Dictionary<string, string>
            {
                { "Value", val }
            };
            var result = evaluator.EvaluateWithValues(formula, parameters);
            return result;
        }

        public object TasAlertDefinition_EvaluateMap(IDictionary<string, string> values, string formula)
        {
            if (string.IsNullOrWhiteSpace(formula)) throw new ArgumentException("Fórmula vacía");
            var evaluator = new FormulaEvaluator();
            // Usar EvaluateRaw para obtener el resultado exacto (sin convertir a bit)
            var evaluation = evaluator.EvaluateRaw(formula, new Dictionary<string, string>(values));

            if (!evaluation.Ok)
            {
                throw new ArgumentException($"Error al evaluar: {evaluation.Error}");
            }

            // Devolver el resultado tal cual (puede ser número, booleano, string, etc.)
            return evaluation.Result;
        }

        public List<GenObjectAliasCE> TasAlertDefinition_Tables(string search)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasAlertDefinition_Tables(search);
            }
        }

        public List<GenObjectAliasCE> TasAlertDefinition_Columns(string tableName)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasAlertDefinition_Columns(tableName);
            }
        }
        #endregion
        private string GetOperatorSymbol(int typeCondition)
        {
            switch (typeCondition)
            {
                case 1: return ">";      // Mayor
                case 2: return "<";      // Menor
                case 3: return ">=";     // Mayor Igual
                case 4: return "<=";     // Menor Igual
                default: return string.Empty;
            }
        }

    }
}
