using System;

namespace SunExpert.Quality.Domain.Customize
{
    public class QaRawMaterialSupplierCE
    {
        public int RmsID { get; set; }
        public int? PrdID { get; set; } // Productor
        public string PrdText { get; set; }
        public string PrdCardCode { get; set; }
        public int? FagID { get; set; } //Fundo
        public string FagName { get; set; }
        public string FagPlotReference { get; set; }
        public int? FltID { get; set; } // Lote
        public string FltName { get; set; }
        public int CmaID { get; set; } // Campaña
        public string CmaName { get; set; }
        public string FltCodSenasa { get; set; }
        public string ZonIDText { get; set; }
        public byte? TypeCrop { get; set; } // Tipo de Fruta - CONVENCIONAL
        public string TypeCropText { get; set; }
        public byte? TypeCultive { get; set; } // Tipo Cultivo - MANGO
        public string TypeCultiveText { get; set; }
        public int? VrtID { get; set; } // Variedad Mango - Edward
        public string VrtIDText { get; set; }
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
        public string StatusText { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
