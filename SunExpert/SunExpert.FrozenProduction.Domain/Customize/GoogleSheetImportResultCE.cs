using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    /// <summary>
    /// DTO que encapsula el resultado de leer un Google Sheet
    /// con la misma estructura que la plantilla Excel de importación de pallets.
    /// Header: filas 1-8 | Datos de pallets: fila 9 en adelante.
    /// </summary>
    public class GoogleSheetImportResultCE
    {
        // ── Header info (filas 1-8 del Sheet) ───────────────────────────────
        public string PrepackingDate  { get; set; }
        public string ClientName      { get; set; }
        public string ShipmentNumber  { get; set; }
        public string Version         { get; set; }
        public string OvNumber        { get; set; }

        public string VarietyName     { get; set; }   // H1
        public string CutName         { get; set; }   // H2
        public string PackingName     { get; set; }   // H3
        public string ReasonChange    { get; set; }   // H4

        // ── Filas de detalle (fila 9 en adelante) ───────────────────────────
        public List<GoogleSheetRowCE> Rows { get; set; } = new List<GoogleSheetRowCE>();
    }

    /// <summary>
    /// Representa una fila de datos (pallet detail) leída del Google Sheet.
    /// Columnas A-O → misma estructura que la plantilla Excel.
    /// </summary>
    public class GoogleSheetRowCE
    {
        public int    PalletNumber          { get; set; }   // A
        public string Code                  { get; set; }   // B
        public string SupplierID            { get; set; }   // C
        public string TraceabilityCode      { get; set; }   // D
        public double BoxQuantity           { get; set; }   // E
        public double WeightKg              { get; set; }   // F
        public string CustomerLot           { get; set; }   // G
        public string ExpirationDate        { get; set; }   // H
        public string ProductionDate        { get; set; }   // I
        public string CLP                   { get; set; }   // J
        public string ProductDescription    { get; set; }   // K
        public string AdditionalData        { get; set; }   // L
        public string ShipmentPalletNumber  { get; set; }   // M
        public string Observations          { get; set; }   // N
        public string Aux1                  { get; set; }   // O
    }
}
