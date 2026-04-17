using NCalc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
namespace SunExpert.TechnicalAssistance.Domain.DTO
{
    public class FormulaEvaluator
    {
        /// <summary>
        /// Valida una fórmula y verifica que retorne0 o1 (booleano)
        ///1) Debe contener al menos un comparador (>, >=, <, <=, =, <>) o un IF(cond,1,0)
        ///2) El resultado evaluado (con variables como0) debe ser bool o número0/1
        /// </summary>
        public (bool IsValid, string Error, int? Bit) ValidateFormula(string formula)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(formula))
                    return (false, "La fórmula no puede estar vacía", null);

                // Preprocesar porcentajes
                formula = PreprocessPercentages(formula);
                string normalizedFormula = NormalizeIdentifiersForValidation(formula);
                // Normalizar operadores lógicos (NCalc es sensible a 'and', 'or', 'not')
                normalizedFormula = NormalizeLogicalOperators(normalizedFormula);

                // Debe contener comparación o IF para ser condicional
                if (!LooksBoolean(normalizedFormula))
                    return (false, "La fórmula debe ser condicional (comparador: >, <, >=, <=, =, <> o IF(cond,1,0))", null);

                var exp = new Expression(normalizedFormula, EvaluateOptions.IgnoreCase);
                RegisterFunctions(exp);
                // Variables desconocidas ->0
                exp.EvaluateParameter += (name, args) => { args.Result = 0m; };

                var result = exp.Evaluate();
                if (result is string)
                    return (false, "La fórmula produce texto; debe producir valor numérico o booleano", null);

                int bit = ToBit(result);
                // Si no es0/1 pero proviene de una comparación o IF igualmente se normaliza (ej: comparación devuelve bool)
                return (true, null, bit);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        /// <summary>
        /// Evalúa una fórmula con valores específicos
        /// </summary>
        public (bool Ok, string Error, int? Bit) EvaluateWithValues(string formula, Dictionary<string, string> values)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(formula))
                    return (false, "La fórmula no puede estar vacía", null);

                formula = PreprocessPercentages(formula);
                string normalizedFormula = NormalizeIdentifiersForValidation(formula);
                normalizedFormula = NormalizeLogicalOperators(normalizedFormula);
                var exp = new Expression(normalizedFormula, EvaluateOptions.IgnoreCase);
                RegisterFunctions(exp);
                var valuesDict = NormalizeValueKeys(values);
                exp.EvaluateParameter += (name, args) =>
                {
                    if (valuesDict != null && valuesDict.TryGetValue(name, out var value))
                        args.Result = CoerceValue(value);
                    else
                        args.Result = 0m;
                };
                var result = exp.Evaluate();
                int bit = ToBit(result);
                return (true, null, bit);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        /// <summary>
        /// Evalúa una fórmula y devuelve el resultado RAW sin convertir a bit
        /// </summary>
        public (bool Ok, string Error, object Result) EvaluateRaw(string formula, Dictionary<string, string> values)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(formula))
                    return (false, "La fórmula no puede estar vacía", null);

                formula = PreprocessPercentages(formula);
                string normalizedFormula = NormalizeIdentifiersForValidation(formula);
                normalizedFormula = NormalizeLogicalOperators(normalizedFormula);
                var exp = new Expression(normalizedFormula, EvaluateOptions.IgnoreCase);
                RegisterFunctions(exp);
                var valuesDict = NormalizeValueKeys(values);
                exp.EvaluateParameter += (name, args) =>
                {
                    if (valuesDict != null && valuesDict.TryGetValue(name, out var value))
                        args.Result = CoerceValue(value);
                    else
                        args.Result = 0m;
                };
                var result = exp.Evaluate();
                return (true, null, result);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public string GenerateSql(string formula, Dictionary<string, (string Table, string Column)> aliasMappings)
        {
            if (string.IsNullOrWhiteSpace(formula)) return string.Empty;
            formula = PreprocessPercentages(formula);
            var normalizedMappings = new Dictionary<string, (string Table, string Column)>(StringComparer.OrdinalIgnoreCase);
            foreach (var kvp in aliasMappings)
            {
                normalizedMappings[kvp.Key] = kvp.Value;
                string normalized = kvp.Key.Replace(" ", "_");
                if (!normalizedMappings.ContainsKey(normalized))
                    normalizedMappings[normalized] = kvp.Value;
            }
            var variables = ExtractVariables(formula);
            string sqlFormula = formula;
            foreach (var variable in variables.OrderByDescending(v => v.Length))
            {
                if (normalizedMappings.TryGetValue(variable, out var mapping))
                {
                    string physicalName = $"{mapping.Table}.{mapping.Column}";
                    string pattern = $@"\b{Regex.Escape(variable)}\b";
                    sqlFormula = Regex.Replace(sqlFormula, pattern, physicalName, RegexOptions.IgnoreCase);
                }
            }
            sqlFormula = AddSpacesAroundOperators(sqlFormula);
            sqlFormula = ConvertToSqlSyntax(sqlFormula);
            return sqlFormula;
        }

        public List<string> ExtractVariables(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula)) return new List<string>();
            var matches = Regex.Matches(formula, @"\b[a-zA-Z_][a-zA-Z0-9_]*\b");
            var variables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
 {"IF","ABS","ROUND","MIN","MAX","SUM","AVG","COUNT","SQRT","AND","OR","NOT","TRUE","FALSE","DATE","DATEDIFF","ADDDAYS"};
            foreach (Match match in matches)
            {
                string varName = match.Value;
                if (!reserved.Contains(varName)) variables.Add(varName);
            }
            return variables.ToList();
        }

        #region Helpers Privados
        private string PreprocessPercentages(string formula) => Regex.Replace(formula, @"(\d+(?:\.\d+)?)\s*%", "($1/100)", RegexOptions.IgnoreCase);
        private string NormalizeIdentifiersForValidation(string formula) => Regex.Replace(formula, @"\b([a-zA-Z_][a-zA-Z0-9_]*)\.([a-zA-Z_][a-zA-Z0-9_]*)\b", "$1_$2", RegexOptions.IgnoreCase);
        private string NormalizeLogicalOperators(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula)) return formula;
            formula = Regex.Replace(formula, @"\bAND\b", "and", RegexOptions.IgnoreCase);
            formula = Regex.Replace(formula, @"\bOR\b", "or", RegexOptions.IgnoreCase);
            formula = Regex.Replace(formula, @"\bNOT\b", "not", RegexOptions.IgnoreCase);
            return formula;
        }
        private string AddSpacesAroundOperators(string formula)
        {
            formula = Regex.Replace(formula, @"(\S)(>=|<=|<>|!=)(\S)", "$1 $2 $3");
            formula = Regex.Replace(formula, @"(\S)([><=])(\S)", "$1 $2 $3");
            formula = Regex.Replace(formula, @"\s+", " ");
            return formula.Trim();
        }
        private int ToBit(object value)
        {
            if (value is bool b) return b ? 1 : 0;
            if (value == null) return 0;
            // Si es numérico, convertir; si no, true para valores no cero/true
            if (value is IConvertible)
            {
                try
                {
                    decimal num = Convert.ToDecimal(value);
                    if (num == 0m) return 0;
                    if (num == 1m) return 1;
                    return num != 0m ? 1 : 0;
                }
                catch { }
            }
            return 0;
        }
        private string ConvertToSqlSyntax(string formula)
        {
            formula = Regex.Replace(formula, @"\band\b", "AND", RegexOptions.IgnoreCase);
            formula = Regex.Replace(formula, @"\bor\b", "OR", RegexOptions.IgnoreCase);
            formula = Regex.Replace(formula, @"\bnot\b", "NOT", RegexOptions.IgnoreCase);
            formula = Regex.Replace(formula, @"\bIF\s*\(", "IIF(", RegexOptions.IgnoreCase);
            // Opcional: mapear DATE('yyyy-mm-dd') -> CAST('yyyy-mm-dd' AS date)
            formula = Regex.Replace(formula, @"\bDATE\s*\(\s*'([^']+)'\s*\)", m => $"CAST('{m.Groups[1].Value}' AS date)", RegexOptions.IgnoreCase);
            // ADDDAYS(date, n) -> DATEADD(DAY, n, date)
            formula = Regex.Replace(formula, @"\bADDDAYS\s*\(\s*([^,]+)\s*,\s*([^\)]+)\)", "DATEADD(DAY, $2, $1)", RegexOptions.IgnoreCase);
            // DATEDIFF('day', a, b) -> DATEDIFF(DAY, a, b)
            formula = Regex.Replace(
                formula,
                @"\bDATEDIFF\s*\(\s*'?(day|d|hour|h|minute|min|m|second|s)'?\s*,\s*([^,]+?)\s*,\s*([^)]+?)\s*\)",
                m =>
                {
                    string u = m.Groups[1].Value.ToLowerInvariant();

                    string sql =
                        (u == "day" || u == "d") ? "DAY" :
                        (u == "hour" || u == "h") ? "HOUR" :
                        (u == "minute" || u == "min" || u == "m") ? "MINUTE" :
                        "SECOND";

                    return $"DATEDIFF({sql}, {m.Groups[2].Value}, {m.Groups[3].Value})";
                },
                RegexOptions.IgnoreCase
            );

            return formula;
        }
        private void RegisterFunctions(Expression exp)
        {
            exp.EvaluateFunction += (name, args) =>
            {
                var n = name?.ToUpperInvariant();
                if (n == "IF" && args.Parameters.Length == 3)
                {
                    bool cond = Convert.ToBoolean(args.Parameters[0].Evaluate());
                    args.Result = cond ? args.Parameters[1].Evaluate() : args.Parameters[2].Evaluate();
                }
                else if (n == "ABS" && args.Parameters.Length == 1)
                { args.Result = Math.Abs(Convert.ToDecimal(args.Parameters[0].Evaluate())); }
                else if (n == "ROUND" && (args.Parameters.Length == 1 || args.Parameters.Length == 2))
                { var v = Convert.ToDecimal(args.Parameters[0].Evaluate()); int d = args.Parameters.Length == 2 ? Convert.ToInt32(args.Parameters[1].Evaluate()) : 0; args.Result = Math.Round(v, d); }
                else if (n == "MIN" && args.Parameters.Length >= 1)
                { decimal min = decimal.MaxValue; foreach (var p in args.Parameters) { var vv = Convert.ToDecimal(p.Evaluate()); if (vv < min) min = vv; } args.Result = min; }
                else if (n == "MAX" && args.Parameters.Length >= 1)
                { decimal max = decimal.MinValue; foreach (var p in args.Parameters) { var vv = Convert.ToDecimal(p.Evaluate()); if (vv > max) max = vv; } args.Result = max; }
                else if (n == "SUM" && args.Parameters.Length >= 1)
                { decimal sum = 0m; foreach (var p in args.Parameters) sum += Convert.ToDecimal(p.Evaluate()); args.Result = sum; }
                else if (n == "AVG" && args.Parameters.Length >= 1)
                { decimal sum = 0m; foreach (var p in args.Parameters) sum += Convert.ToDecimal(p.Evaluate()); args.Result = sum / args.Parameters.Length; }
                else if (n == "COUNT")
                { args.Result = args.Parameters.Length; }
                else if (n == "SQRT" && args.Parameters.Length == 1)
                { var v = Convert.ToDecimal(args.Parameters[0].Evaluate()); args.Result = (decimal)Math.Sqrt((double)v); }
                else if (n == "+" && args.Parameters.Length == 2)
                { args.Result = Convert.ToDecimal(args.Parameters[0].Evaluate()) + Convert.ToDecimal(args.Parameters[1].Evaluate()); }
                else if (n == "-" && args.Parameters.Length == 2)
                { args.Result = Convert.ToDecimal(args.Parameters[0].Evaluate()) - Convert.ToDecimal(args.Parameters[1].Evaluate()); }
                else if (n == "*" && args.Parameters.Length == 2)
                { args.Result = Convert.ToDecimal(args.Parameters[0].Evaluate()) * Convert.ToDecimal(args.Parameters[1].Evaluate()); }
                else if (n == "/" && args.Parameters.Length == 2)
                { var v1 = Convert.ToDecimal(args.Parameters[0].Evaluate()); var v2 = Convert.ToDecimal(args.Parameters[1].Evaluate()); if (v2 == 0m) throw new DivideByZeroException("División por cero en función '/'"); args.Result = v1 / v2; }
                else if (n == "DATE" && args.Parameters.Length == 1)
                {
                    var raw = args.Parameters[0].Evaluate();
                    if (raw == null) { args.Result = DateTime.MinValue; }
                    else if (raw is DateTime dt) { args.Result = dt; }
                    else { args.Result = ParseDateFlexible(Convert.ToString(raw, CultureInfo.InvariantCulture)); }
                }
                else if (n == "ADDDAYS" && args.Parameters.Length == 2)
                {
                    var d0 = args.Parameters[0].Evaluate();
                    var n0 = args.Parameters[1].Evaluate();
                    var dt = d0 is DateTime dd ? dd : ParseDateFlexible(Convert.ToString(d0, CultureInfo.InvariantCulture));
                    var days = Convert.ToInt32(n0);
                    args.Result = dt.AddDays(days);
                }
                else if (n == "DATEDIFF" && args.Parameters.Length == 3)
                {
                    var unitRaw = Convert.ToString(args.Parameters[0].Evaluate(), CultureInfo.InvariantCulture) ?? "day";
                    var a0 = args.Parameters[1].Evaluate();
                    var b0 = args.Parameters[2].Evaluate();
                    var a = a0 is DateTime da ? da : ParseDateFlexible(Convert.ToString(a0, CultureInfo.InvariantCulture));
                    var b = b0 is DateTime db ? db : ParseDateFlexible(Convert.ToString(b0, CultureInfo.InvariantCulture));
                    var u = unitRaw.ToLowerInvariant();
                    int diff;
                    if (u == "day" || u == "d") diff = (int)(b.Date - a.Date).TotalDays;
                    else if (u == "hour" || u == "h") diff = (int)(b - a).TotalHours.GetHashCode();
                    else if (u == "minute" || u == "min" || u == "m") diff = (int)(b - a).TotalMinutes.GetHashCode();
                    else diff = (int)(b - a).TotalSeconds.GetHashCode();
                    args.Result = diff;
                }
                else { throw new ArgumentException($"Función '{name}' no reconocida o parámetros inválidos"); }
            };
        }
        private Dictionary<string, string> NormalizeValueKeys(Dictionary<string, string> values)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); if (values == null) return dict; foreach (var kvp in values) { if (!dict.ContainsKey(kvp.Key)) dict[kvp.Key] = kvp.Value; var normalized = NormalizeIdentifiersForValidation(kvp.Key); if (!dict.ContainsKey(normalized)) dict[normalized] = kvp.Value; var dotted = kvp.Key.Replace("_", "."); if (!dict.ContainsKey(dotted)) dict[dotted] = kvp.Value; }
            return dict;
        }
        private object CoerceValue(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0m;
            // bool/num
            if (bool.TryParse(raw, out var b)) return b;
            if (raw == "1") return 1m; if (raw == "0") return 0m;
            // date flexible
            var dt = TryParseDateFlexible(raw, out var dtx) ? (object)dtx : null;
            if (dt != null) return dt;
            // decimal flexible
            if (TryParseDecimalFlexible(raw, out var d)) return d;
            return raw;
        }
        private bool TryParseDecimalFlexible(string s, out decimal value)
        {
            value = 0m; if (string.IsNullOrWhiteSpace(s)) return false; var styles = NumberStyles.Float | NumberStyles.AllowThousands; if (decimal.TryParse(s, styles, CultureInfo.CurrentCulture, out value)) return true; if (decimal.TryParse(s, styles, CultureInfo.InvariantCulture, out value)) return true; var swapped = s.Replace(',', '.'); if (decimal.TryParse(swapped, styles, CultureInfo.InvariantCulture, out value)) return true; swapped = s.Replace('.', ','); if (decimal.TryParse(swapped, styles, CultureInfo.CurrentCulture, out value)) return true; return false;
        }
        private bool TryParseDateFlexible(string s, out DateTime value)
        {
            value = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(s)) return false;
            // soportar yyyy-MM-dd, dd/MM/yyyy, dd-MM-yyyy
            var fmts = new[] { "yyyy-MM-dd", "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm:ss" };
            if (DateTime.TryParseExact(s.Trim(), fmts, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out value)) return true;
            if (DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out value)) return true;
            return false;
        }
        private DateTime ParseDateFlexible(string s)
        {
            if (TryParseDateFlexible(s, out var dt)) return dt; throw new ArgumentException($"Fecha inválida: '{s}'");
        }
        private bool LooksBoolean(string f)
        {
            if (string.IsNullOrWhiteSpace(f)) return false; var upper = f.ToUpperInvariant(); if (Regex.IsMatch(upper, @"\bIF\s*\(", RegexOptions.IgnoreCase)) return true; if (Regex.IsMatch(f, @"(<=|>=|<>|!=|=|<|>)")) return true; return false;
        }
        #endregion
    }
}
