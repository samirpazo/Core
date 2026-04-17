using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPositionObservationCE
    {
        public int PsoID { get; set; }
        public string PsoDescription { get; set; }
        public int TypeObservation { get; set; }
        public int DocEntry { get; set; }
        public byte? TypeAction { get; set; }
        public string TypeActionName { get; set; }
        public string TypeActionColor { get; set; }
        public byte? PsoStatus { get; set; }
        public string PsoStatusName { get; set; }
        public string PsoStatusColor { get; set; }
        public int UsrCreateID { get; set; }
        public int PstID { get; set; }
        public DateTime? DateAction { get; set; }
        public DateTime? SecCreate { get; set; }
        public string Reason { get; set; }

        public int? PsoIDCorrection { get; set; }
        public DateTime? PsoDateCorrection { get; set; }
        public int? PsoUsrIDCorrection { get; set; }
        public string PsoDescriptionRefused { get; set; }

    }
}
