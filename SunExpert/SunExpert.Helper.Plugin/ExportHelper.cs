using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Drawing;
using System.IO;

namespace SunExpert.Helper.Plugin
{
    public static class ExportHelper
    {
        /// <summary>
        /// Generar un Excel con formato general
        /// </summary>
        /// <param name="dt">Datatable de datos</param>
        /// <param name="header">Cabecera de reporte</param>
        /// <param name="subheader">SubCabecera de reporte</param>
        /// <returns>Excel EPPLUS</returns>
        /// 

        public static ExcelPackage DataTableToExcelGeneral(DataTable dt, string header, string subheader, int showtitle = 1, int showsubtitle = 1, int showborder = 1, string bgheader = "", string colorheader = "")
        {
            ExcelPackage pck = new ExcelPackage();
            var ws = pck.Workbook.Worksheets.Add("REPORTE");

            //ws.Cells.Style.Fill.PatternType = ExcelFillStyle.Solid;
            //ws.Cells.Style.Fill.BackgroundColor.SetColor(Color.White);

            int startRow = 1;

            // =========================
            // TITLE
            // =========================
            if (showtitle == 1)
            {
                ws.Row(startRow).Height = 30;
                var cellRange = ws.Cells[startRow, 1, startRow, dt.Columns.Count];
                cellRange.Merge = true;
                cellRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cellRange.Style.Fill.BackgroundColor.SetColor(Color.White);
                cellRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cellRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cellRange.Style.Font.Bold = true;
                cellRange.Style.Font.Size = 14;
                ws.Cells[startRow, 1].Value = header;

                startRow++;
            }

            // =========================
            // SUBTITLE / FILTER
            // =========================
            if (showsubtitle == 1)
            {
                ws.Row(startRow).Height = 25;
                var cellRange = ws.Cells[startRow, 1, startRow, dt.Columns.Count];
                cellRange.Merge = true;
                cellRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cellRange.Style.Fill.BackgroundColor.SetColor(Color.White);
                cellRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cellRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                ws.Cells[startRow, 1].Value = subheader;

                startRow++;
            }

            // =========================
            // TABLE HEADER
            // =========================
            ws.Row(startRow).Height = 25;
            var headerRange = ws.Cells[startRow, 1, startRow, dt.Columns.Count];
            headerRange.Style.Font.Size = 10;
            headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;

            headerRange.Style.Fill.BackgroundColor.SetColor(
                string.IsNullOrEmpty(bgheader) ? Color.MidnightBlue : ColorTranslator.FromHtml(bgheader)
            );
            headerRange.Style.Font.Color.SetColor(
                string.IsNullOrEmpty(colorheader) ? Color.White : ColorTranslator.FromHtml(colorheader)
            );

            headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            headerRange.Style.Font.Bold = true;
            headerRange.Style.ShrinkToFit = true;

            ws.Cells[startRow, 1].LoadFromDataTable(dt, true);

            // =========================
            // BORDERS
            // =========================
            if (showborder == 1)
            {
                var borderRange = ws.Cells[
                    (showtitle == 1 ? 1 : startRow),
                    1,
                    startRow + dt.Rows.Count,
                    dt.Columns.Count
                ];

                borderRange.Style.Border.Top.Style =
                borderRange.Style.Border.Left.Style =
                borderRange.Style.Border.Right.Style =
                borderRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

            // =========================
            // AUTOFIT
            // =========================
            ws.Cells[ws.Dimension.Address].AutoFitColumns();

            return pck;
        }


        public static ExcelPackage DataTableToExcelGeneralNew(DataTable dt, string header, string subheader)
        {
            ExcelPackage pck = new ExcelPackage();
            var ws = pck.Workbook.Worksheets.Add("REPORTE");

            //ws.Cells.Style.Fill.PatternType = ExcelFillStyle.Solid;
            //ws.Cells.Style.Fill.BackgroundColor.SetColor(Color.White);

            ExcelRange cellRang;
            cellRang = ws.Cells[1, 1, dt.Rows.Count + 3, dt.Columns.Count];
            cellRang.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            cellRang.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            cellRang.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            cellRang.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            cellRang.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            //Cabecera
            ws.Row(1).Height = 30;
            cellRang = ws.Cells[1, 1, 1, dt.Columns.Count];
            cellRang.Merge = true;
            cellRang.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cellRang.Style.Fill.BackgroundColor.SetColor(Color.White);
            cellRang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            cellRang.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            cellRang.Style.Font.Bold = true;
            cellRang.Style.Font.Size = 10;
            ws.Cells[1, 1].Value = header;

            //Filtro
            ws.Row(2).Height = 25;
            cellRang = ws.Cells[2, 1, 2, dt.Columns.Count];
            cellRang.Merge = true;
            cellRang.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cellRang.Style.Fill.BackgroundColor.SetColor(Color.White);
            cellRang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            cellRang.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            ws.Cells[2, 1].Value = subheader;

            //Data
            ws.Row(3).Height = 25;
            cellRang = ws.Cells[3, 1, 3, dt.Columns.Count];
            cellRang.Style.Font.Size = 10;
            cellRang.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cellRang.Style.Fill.BackgroundColor.SetColor(Color.MidnightBlue);
            cellRang.Style.Font.Color.SetColor(Color.White);
            cellRang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            cellRang.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            cellRang.Style.Font.Bold = true;
            cellRang.Style.ShrinkToFit = true;

            ws.Cells[3, 1].LoadFromDataTable(dt, true);
            cellRang.AutoFitColumns();
            ws.Cells.AutoFitColumns();

            return pck;
        }
        /// <summary>
        /// Convertir excel a stream
        /// </summary>
        /// <param name="ds">Excel EPPLUS</param>
        /// Excel por plantilla
        public static MemoryStream ExcelToStream(ExcelPackage pck)
        {
            MemoryStream fileStream = new MemoryStream();

            pck.SaveAs(fileStream);
            fileStream.Position = 0;

            return fileStream;

        }
    }
}
