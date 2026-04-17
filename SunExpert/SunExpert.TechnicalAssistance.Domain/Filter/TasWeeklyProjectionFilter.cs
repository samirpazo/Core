namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class TasWeeklyProjectionFilter
    {
        public int? CmaID { get; set; }
        public int? PrsSuperviceID { get; set; }
        public string FltID { get; set; }
        public int? PdsID { get; set; } //Semana
        public int? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte? TypeWeeklyProjection { get; set; }
        public int? WptYear { get; set; }
    }
}
