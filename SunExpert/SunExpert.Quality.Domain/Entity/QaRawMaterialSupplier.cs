using System;

namespace SunExpert.Quality.Domain.Entity
{
    public class QaRawMaterialSupplier
    {
        public int RmsID { get; set; }
        public int PrdID { get; set; }
        public int? FltID { get; set; }
        public int CmaID { get; set; }
        public string AuditReport { get; set; }
        public DateTime? GlobalGapFv { get; set; }
        public string OrganicFv { get; set; }
        public string RainforestFv { get; set; }
        public string GraspFv { get; set; }
        public string SmetaFv { get; set; }
        public string TechnicalReport { get; set; }
        public decimal? HeavyMetalsLimit { get; set; }
        public decimal? CadmiumPpm { get; set; }
        public decimal? LeadPpm { get; set; }
        public DateTime? PesticideAnalysisLimit { get; set; }
        public string TraceResiduePpm { get; set; }
        public string RestrictedExportDestination { get; set; }
        public string RestrictedClient { get; set; }
        public string CanExportToChina { get; set; }
        public string CommentaryAgriculturalOperation { get; set; }
        public string CorrespondingAction { get; set; }
        public string Observation { get; set; }
        public int Status { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
