namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayetteDetail
    {

        public int LydID { get; set; }
        public int LytID { get; set; }
        public int LlpID { get; set; }
        public byte? TypeQualityLayette { get; set; }
        public byte? LydPosition { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte LydState { get; set; }
        public int LydPositionInitial { get; set; }
        public int LydPositionFin { get; set; }
        public int? LypID { get; set; }

        public virtual PrfLayette PrfLayette { get; set; }
    }
}
