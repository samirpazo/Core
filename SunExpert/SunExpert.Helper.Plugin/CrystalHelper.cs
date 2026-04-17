using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Newtonsoft.Json.Linq;
using SunExpert.Helper.Domain.Customize;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SunExpert.Helper.Plugin
{
    public static class CrystalHelper
    {
        /// <summary>
        /// Convierte un reportDocument a secuencia d bytes
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public static byte[] ReportDocumentToByte(ReportDocument document)
        {
            byte[] report;
            Stream str = document.ExportToStream(ExportFormatType.PortableDocFormat);
            report = StreamToBytes(str);

            return report;
        }
        /// <summary>
        /// Convierte un reportDocument en stream
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public static Stream ReportDocumentToStream(ReportDocument document)
        {
            return document.ExportToStream(ExportFormatType.PortableDocFormat);
        }
        /// <summary>
        /// Convierte un stream a bytes
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static byte[] StreamToBytes(Stream input)
        {
            byte[] buffer = new byte[128 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }
        private static DataTable CreateTableDev<T>()
        {
            Type entityType = typeof(T);
            DataTable table = new DataTable(entityType.Name);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(entityType);

            foreach (PropertyDescriptor prop in properties)
            {
                table.Columns.Add(prop.Name, System.Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            return table;
        }
        /// <summary>
        /// Convierte una lista en un datatable adecuado
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable ConvertToDev<T>(List<T> list)
        {
            DataTable table = CreateTableDev<T>();
            Type entityType = typeof(T);
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(entityType);

            foreach (T item in list)
            {
                DataRow row = table.NewRow();

                foreach (PropertyDescriptor prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }

                table.Rows.Add(row);
            }

            return table;
        }

        public static DataTable ConvertJObjectListToDataTable(List<JObject> items)
        {
            var table = new DataTable();

            foreach (var obj in items)
            {
                var dict = obj.ToObject<Dictionary<string, object>>();

                if (table.Columns.Count == 0)
                {
                    foreach (var key in dict.Keys)
                    {
                        table.Columns.Add(key);
                    }
                }

                var row = table.NewRow();
                foreach (var key in dict.Keys)
                {
                    row[key] = dict[key] ?? DBNull.Value;
                }

                table.Rows.Add(row);
            }

            return table;
        }

        public static DataTable ConvertJObjectListToDataTable(List<JObject> items, List<ExcelHeader> headers)
        {
            var table = new DataTable();
            if (items == null || items.Count == 0) return table;

            foreach (var header in headers)
            {
                table.Columns.Add(header.Value, GetColumnType(header.Type));
            }

            foreach (var obj in items)
            {
                var row = table.NewRow();
                foreach (var header in headers)
                {
                    JToken valueToken = obj[header.Value];
                    row[header.Value] = ParseValue(valueToken, header.Type);
                }
                table.Rows.Add(row);
            }
            return table;
        }
        private static Type GetColumnType(string typeName)
        {
            switch (typeName?.ToLower())
            {
                case "decimal":
                case "number":
                    return typeof(decimal);
                case "int":
                case "integer":
                    return typeof(int);
                case "timespan":
                case "time":
                    return typeof(string);
                case "bool":
                case "boolean":
                    return typeof(bool);
                default:
                    return typeof(string);
            }
        }

        private static object ParseValue(JToken token, string typeName)
        {
            if (token == null || token.Type == JTokenType.Null || string.IsNullOrEmpty(token.ToString()))
            {
                return DBNull.Value;
            }

            string valueStr = token.ToString();
            switch (typeName?.ToLower())
            {
                case "decimal":
                case "number":
                    if (decimal.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal decValue))
                        return decValue;
                    break; 

                case "int":
                case "integer":
                    if (int.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out int intValue))
                        return intValue;
                    break;

                case "date":
                    if (DateTime.TryParse(valueStr, new CultureInfo("es-PE"), DateTimeStyles.None, out DateTime parsedDate))
                    {
                        return parsedDate.ToString("dd/MM/yyyy");
                    }
                    return valueStr;

                case "datetime":
                    if (DateTime.TryParse(valueStr, new CultureInfo("es-PE"), DateTimeStyles.None, out DateTime parsedDateTime))
                    {
                        return parsedDateTime.ToString("dd/MM/yyyy HH:mm:ss");
                    }
                    return valueStr;

                case "timespan":
                case "time":
                    if (decimal.TryParse(valueStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal decTime))
                    {
                        var totalSeconds = (int)Math.Round(decTime * 3600);
                        int hours = totalSeconds / 3600;
                        int minutes = (totalSeconds % 3600) / 60;
                        int seconds = totalSeconds % 60;

                        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
                    }

                    if (TimeSpan.TryParse(valueStr, out TimeSpan ts))
                    {
                        return ts.ToString(@"hh\:mm\:ss");
                    }

                    return valueStr;

                case "bool":
                case "boolean":
                    if (bool.TryParse(valueStr, out bool boolValue))
                        return boolValue;
                    break;

                default: 
                    return valueStr; 
            }

            return DBNull.Value;
        }
    }
}
