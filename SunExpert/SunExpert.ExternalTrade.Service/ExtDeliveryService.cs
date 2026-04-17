using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Filter;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        #region Paginación Entregas
        public DataTableAdapter ExtDelivery_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtDelivery_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion


        #region Pallets Entrega
        public List<ExtDeliveryPalletCE> ExtDeliveryPallets_L(ExtSaleOrderFilter flt)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtDeliveryPallets_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Summary Entrega
        public List<ExtDeliverySummaryCE> ExtDeliverySummary_L(ExtSaleOrderFilter flt)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtDeliverySummary_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Detalle Entrega
        public List<ExtDeliveryDetailCE> ExtDeliveryDetail_L(ExtSaleOrderFilter flt)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtDeliveryDetail_L(flt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region Reporte Entrega
        public DataTable ExtDeliveryDetail_R(ExtSaleOrderFilter filter)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtDeliveryDetail_R(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Reporte por Contenedor Entrega
        public ExtDeliveryReportContainerCE ExtDeliveryDetail_RContainer(ExtSaleOrderFilter dtr)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.ExternalTradeRepository.ExtDeliveryDetail_RContainer(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public MemoryStream ExtDeliveryDetail_RContainer_Excel(ExtSaleOrderFilter dtr)
        {
            try
            {
               var data = this.ExtDeliveryDetail_RContainer(dtr);
               return GetDeliveryContainerReportStream(data, "REPORTE ENTREGA POR CONTENEDOR", "");
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        public static ExcelPackage DeliveryContainerReportToExcel(ExtDeliveryReportContainerCE data, string header, string subheader)
        {
            ExcelPackage pck = new ExcelPackage();
            var ws = pck.Workbook.Worksheets.Add("REPORTE");
            var containers = data.Containers ?? new List<ExtContainerHeaderCE>();
            var detail = data.Detail ?? new List<ExtContainerDetailCE>();
            var totalByContainer = data.TotalByContainer ?? new List<ExtContainerTotalCE>();

            int startColData = 5; // Column where container data starts
            int totalCols = startColData + containers.Count; // Total columns including "Total Pallet"

            // Styles
            ws.Cells.Style.Font.Name = "Arial";
            ws.Cells.Style.Font.Size = 10;

            // --- Header Section ---
            // Row 1: Departure week
            ws.Cells[1, 1, 1, 4].Value = "Departure week:";
            ws.Cells[1, 1, 1, 4].Style.Font.Bold = true;
            ws.Cells[1, 1, 1, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[1, startColData + i].Value = containers[i].DepartureWeek;
                ws.Cells[1, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }
            // N° Containers Box
            ws.Cells[1, totalCols, 7, totalCols].Merge = true;
            ws.Cells[1, totalCols].Value = "N° Containers\n" + containers.Count;
            ws.Cells[1, totalCols].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[1, totalCols].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            ws.Cells[1, totalCols].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[1, totalCols].Style.Fill.BackgroundColor.SetColor(Color.Gold);
            ws.Cells[1, totalCols].Style.Border.BorderAround(ExcelBorderStyle.Medium);
            ws.Cells[1, totalCols].Style.WrapText = true;
            ws.Cells[1, totalCols].Style.Font.Bold = true;


            // Row 2: Arrival week
            ws.Cells[2, 1, 2, 4].Value = "Arrival week:";
            ws.Cells[2, 1, 2, 4].Style.Font.Bold = true;
            ws.Cells[2, 1, 2, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[2, startColData + i].Value = containers[i].ArrivalWeek;
                ws.Cells[2, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Row 3: Shipping line
            ws.Cells[3, 1, 3, 4].Value = "Shipping line:";
            ws.Cells[3, 1, 3, 4].Style.Font.Bold = true;
            ws.Cells[3, 1, 3, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[3, startColData + i].Value = containers[i].ShippingLine;
                ws.Cells[3, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Row 4: Vessel
            ws.Cells[4, 1, 4, 4].Value = "Vessel:";
            ws.Cells[4, 1, 4, 4].Style.Font.Bold = true;
            ws.Cells[4, 1, 4, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[4, startColData + i].Value = containers[i].Vessel;
                ws.Cells[4, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[4, startColData + i].Style.WrapText = true;
            }

            // Row 5: Container
            ws.Cells[5, 1, 5, 4].Value = "Container:";
            ws.Cells[5, 1, 5, 4].Style.Font.Bold = true;
            ws.Cells[5, 1, 5, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[5, startColData + i].Value = containers[i].Container;
                ws.Cells[5, startColData + i].Style.Font.Bold = true;
                ws.Cells[5, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Row 6: ETD
            ws.Cells[6, 1, 6, 4].Value = "ETD:";
            ws.Cells[6, 1, 6, 4].Style.Font.Bold = true;
            ws.Cells[6, 1, 6, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[6, startColData + i].Value = containers[i].ETD;
                ws.Cells[6, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Row 7: ETA
            ws.Cells[7, 1, 7, 4].Value = "ETA:";
            ws.Cells[7, 1, 7, 4].Style.Font.Bold = true;
            ws.Cells[7, 1, 7, 4].Merge = true;
            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[7, startColData + i].Value = containers[i].ETA;
                ws.Cells[7, startColData + i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Spacer Row 8

            // --- Table Header Section (Row 9) ---
            int headerRow = 9;
            ws.Cells[headerRow, 1].Value = "Sizes";
            ws.Cells[headerRow, 2].Value = "Location";
            ws.Cells[headerRow, 3].Value = "Type of crop";
            ws.Cells[headerRow, 4].Value = "Variety";

            for (int i = 0; i < containers.Count; i++)
            {
                ws.Cells[headerRow, startColData + i].Value = "PL";
            }
            ws.Cells[headerRow, totalCols].Value = "Total Pallet";

            // Header Style
            var headerRange = ws.Cells[headerRow, 1, headerRow, totalCols];
            headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
            headerRange.Style.Fill.BackgroundColor.SetColor(Color.Gold); // Matching image color
            headerRange.Style.Font.Bold = true;
            headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            headerRange.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            headerRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            headerRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            headerRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            headerRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;

            // Apply borders to individual header cells
            for (int c = 1; c <= totalCols; c++)
            {
                ws.Cells[headerRow, c].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }


            // --- Data Rows ---
            int currentRow = 10;

            // Group data to pivot containers
            var groupedData = detail.GroupBy(x => new { x.Sizes, x.Location, x.TypeOfCrop, x.Variety });

            foreach (var group in groupedData)
            {
                ws.Cells[currentRow, 1].Value = group.Key.Sizes;
                ws.Cells[currentRow, 2].Value = group.Key.Location;
                ws.Cells[currentRow, 3].Value = group.Key.TypeOfCrop;
                ws.Cells[currentRow, 4].Value = group.Key.Variety;

                // Center align fixed columns
                ws.Cells[currentRow, 1, currentRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[currentRow, 1, currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                for (int c = 1; c <= 4; c++) ws.Cells[currentRow, c].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                decimal rowTotal = 0;

                // Fill Container PLs
                for (int i = 0; i < containers.Count; i++)
                {
                    var containerVal = group.FirstOrDefault(x => x.Container == containers[i].Container);
                    var cell = ws.Cells[currentRow, startColData + i];
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    if (containerVal != null && containerVal.PL != 0)
                    {
                        cell.Value = containerVal.PL;
                        cell.Style.Numberformat.Format = "#,##0.00";
                        rowTotal += containerVal.PL;
                    }
                    else
                    {
                        // cell.Value = ""; // Leave empty if no value
                    }
                }

                // Row Total
                var totalCell = ws.Cells[currentRow, totalCols];
                totalCell.Value = rowTotal;
                totalCell.Style.Numberformat.Format = "#,##0.00";
                totalCell.Style.Font.Bold = true;
                totalCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                totalCell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                currentRow++;
            }

            // --- Footer (Totals) ---
            ws.Cells[currentRow, 1, currentRow, 4].Merge = true;
            ws.Cells[currentRow, 1].Value = "Total";
            ws.Cells[currentRow, 1].Style.Font.Bold = true;
            ws.Cells[currentRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[currentRow, 1, currentRow, 4].Style.Border.BorderAround(ExcelBorderStyle.Thin);


            // Container Totals
            for (int i = 0; i < containers.Count; i++)
            {
                var total = totalByContainer.FirstOrDefault(x => x.Container == containers[i].Container);
                var cell = ws.Cells[currentRow, startColData + i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(Color.Gold);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                if (total != null)
                {
                    cell.Value = total.Total;
                    cell.Style.Numberformat.Format = "#,##0.00";
                }
            }

            // Grand Total
            var grandTotalCell = ws.Cells[currentRow, totalCols];
            grandTotalCell.Value = data.GrandTotal;
            grandTotalCell.Style.Numberformat.Format = "#,##0.00";
            grandTotalCell.Style.Font.Bold = true;
            grandTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            grandTotalCell.Style.Fill.BackgroundColor.SetColor(Color.Gold);
            grandTotalCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            grandTotalCell.Style.Border.BorderAround(ExcelBorderStyle.Thin);


            ws.Cells.AutoFitColumns();

            return pck;
        }

        public static MemoryStream GetDeliveryContainerReportStream(ExtDeliveryReportContainerCE data, string header, string subheader)
        {
            using (var pck = DeliveryContainerReportToExcel(data, header, subheader))
            {
                return ExportHelper.ExcelToStream(pck);
            }
        }
    }
}
