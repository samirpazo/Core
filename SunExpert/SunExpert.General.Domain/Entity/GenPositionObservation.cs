namespace SunExpert.General.Domain.Entity
{
    public class GenPositionObservation
    {
        public int PsoID { get; set; }
        public int PstID { get; set; }
        public string PsoDescription { get; set; }
        public int TypeObservation { get; set; }
        public int DocEntry { get; set; }
        public byte? TypeAction { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte? PsoStatus { get; set; }
        public string Reason { get; set; }
        public int? PsoIDCorrection { get; set; }
        public int? PsoUsrIDCorrection { get; set; }
    }
}
