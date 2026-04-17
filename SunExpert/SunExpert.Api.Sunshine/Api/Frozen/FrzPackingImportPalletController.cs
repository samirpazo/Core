using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Frozen
{
    [Authorize]
    [RoutePrefix("api/FrzPackingImportPallet")]
    public class FrzPackingImportPalletController : BaseApiController
    {
        private IFrozenProductionService _frozenProductionService;
        public FrzPackingImportPalletController(IFrozenProductionService _frozenProductionService)
        {
            this._frozenProductionService = _frozenProductionService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult FrzPackingImportPallet_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _frozenProductionService.FrzPackingImportPallet_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult FrzPackingImportPallet_S(FrzPackingImportPallet obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_frozenProductionService.FrzPackingImportPallet_S(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("getList")]
        public IHttpActionResult FrzPackingImportPallet_GetList([FromBody] FrzPackingImportPalletCE dto, int requestID)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.PalIDs))
                    return Ok(new List<FrzPackingImportPalletCE>());

                return Ok(_frozenProductionService.FrzPackingImportPallet_L(dto));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("getHeaderList")]
        public IHttpActionResult FrzPackingImportPalletHeader_GetList([FromBody] FrzPackingImportPalletHeaderCE dto, int requestID)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.PalShipmentNumber))
                    return Ok(new List<FrzPackingImportPalletHeaderCE>());

                return Ok(_frozenProductionService.FrzPackingImportPalletHeader_L(dto));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Lee datos directamente desde el Google Sheet configurado en Web.config.
        /// La lógica está aquí porque Google.Apis.* ya está instalado en este proyecto (Api.Sunshine).
        /// Web.config requiere: GOOGLE_CREDENTIALS_PATH, GOOGLE_SPREADSHEET_ID, GOOGLE_SHEET_NAME
        /// </summary>
        [HttpGet]
        [Route("readGoogleSheet")]
        public IHttpActionResult ReadGoogleSheet(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID)
                    return BadRequest("Credenciales Incorrectas");

                // ── Leer configuración desde Web.config ───────────────────────────
                string credentialsPath = ConfigurationManager.AppSettings["GOOGLE_CREDENTIALS_PATH"];
                string spreadsheetId   = ConfigurationManager.AppSettings["GOOGLE_SPREADSHEET_ID"];
                string sheetName       = ConfigurationManager.AppSettings["GOOGLE_SHEET_NAME"] ?? "Hoja1";

                if (string.IsNullOrEmpty(credentialsPath) || !File.Exists(credentialsPath))
                    return BadRequest($"No se encontró el archivo de credenciales en: {credentialsPath}");

                if (string.IsNullOrEmpty(spreadsheetId))
                    return BadRequest("GOOGLE_SPREADSHEET_ID no está configurado en Web.config.");

                // ── Autenticación con Service Account ────────────────────────────
                GoogleCredential credential;
                using (var stream = new FileStream(credentialsPath, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleCredential
                        .FromStream(stream)
                        .CreateScoped(SheetsService.Scope.SpreadsheetsReadonly);
                }

                var sheetsService = new SheetsService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName       = "SunExpert-GoogleSheets"
                });

                // ── Rangos del Sheet (misma estructura que plantilla Excel) ────────
                // Header: filas 1-8 (columnas A-H)
                // Datos:  fila 9 en adelante (columnas A-O)
                string headerRange = $"{sheetName}!A1:H8";
                string dataRange   = $"{sheetName}!A9:O";

                var headerValues = sheetsService.Spreadsheets.Values.Get(spreadsheetId, headerRange).Execute().Values;
                var dataValues   = sheetsService.Spreadsheets.Values.Get(spreadsheetId, dataRange).Execute().Values;

                // ── Mapear header ────────────────────────────────────────────────
                var result = new GoogleSheetImportResultCE
                {
                    PrepackingDate = GetCell(headerValues, 0, 1),  // B1
                    ClientName     = GetCell(headerValues, 1, 1),  // B2
                    ShipmentNumber = GetCell(headerValues, 2, 1),  // B3
                    Version        = GetCell(headerValues, 3, 1),  // B4
                    OvNumber       = GetCell(headerValues, 4, 1),  // B5
                    VarietyName    = GetCell(headerValues, 0, 7),  // H1
                    CutName        = GetCell(headerValues, 1, 7),  // H2
                    PackingName    = GetCell(headerValues, 2, 7),  // H3
                    ReasonChange   = GetCell(headerValues, 3, 7),  // H4
                    Rows           = new List<GoogleSheetRowCE>()
                };

                // ── Mapear filas de datos ────────────────────────────────────────
                if (dataValues != null)
                {
                    foreach (var row in dataValues)
                    {
                        int palletNum   = ParseInt(GetRowCell(row, 0));
                        string trazabil = GetRowCell(row, 3);

                        if (palletNum <= 0 || string.IsNullOrWhiteSpace(trazabil))
                            continue;

                        result.Rows.Add(new GoogleSheetRowCE
                        {
                            PalletNumber         = palletNum,
                            Code                 = GetRowCell(row, 1),
                            SupplierID           = GetRowCell(row, 2),
                            TraceabilityCode     = trazabil,
                            BoxQuantity          = ParseDouble(GetRowCell(row, 4)),
                            WeightKg             = ParseDouble(GetRowCell(row, 5)),
                            CustomerLot          = GetRowCell(row, 6),
                            ExpirationDate       = GetRowCell(row, 7),
                            ProductionDate       = GetRowCell(row, 8),
                            CLP                  = GetRowCell(row, 9),
                            ProductDescription   = GetRowCell(row, 10),
                            AdditionalData       = GetRowCell(row, 11),
                            ShipmentPalletNumber = GetRowCell(row, 12),
                            Observations         = GetRowCell(row, 13),
                            Aux1                 = GetRowCell(row, 14)
                        });
                    }
                }

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest($"Error al leer Google Sheet: {e.Message}");
            }
        }

        // ── Helpers privados ─────────────────────────────────────────────────────

        private static string GetCell(IList<IList<object>> values, int row, int col)
        {
            if (values == null || row >= values.Count) return "";
            var r = values[row];
            if (col >= r.Count) return "";
            return r[col]?.ToString()?.Trim() ?? "";
        }

        private static string GetRowCell(IList<object> row, int col)
        {
            if (row == null || col >= row.Count) return "";
            return row[col]?.ToString()?.Trim() ?? "";
        }

        private static int ParseInt(string val)
            => int.TryParse(val, out int n) ? n : 0;

        private static double ParseDouble(string val)
        {
            if (string.IsNullOrEmpty(val)) return 0;
            val = val.Replace(",", ".");
            return double.TryParse(val,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double d) ? d : 0;
        }
    }
}
