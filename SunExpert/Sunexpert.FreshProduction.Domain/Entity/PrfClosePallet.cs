using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfClosePallet
    {
        public int DocEntry { get; set; } //int
        public string U_SYP_LINEA_EMPAQUE { get; set; } //nvarchar
        public int? DocNum { get; set; } //int
        public string U_SYP_NUMOBMA { get; set; } //nvarchar
        public char status { get; set; } //char
        public string U_SYP_ESTADO { get; set; } //nvarchar
        public DateTime? PostDate { get; set; } //datetime
        public DateTime? DueDate { get; set; } //datetime
        public string BatchNum { get; set; } //nvarchar
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal? PlannedQty { get; set; }
        public decimal? CmpltQty { get; set; }
        public string Comments { get; set; }
    }
}
