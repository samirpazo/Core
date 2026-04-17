using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitPerformedApplicationCE
    {
        public int? PapID { get; set; }
        public int? Line { get; set; }
        public string TasProductsApplicationName { get; set; }
        public int? VstID { get; set; }
        public decimal? PapLiterWater { get; set; }
        public DateTime? PapDate { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeApplication { get; set; }
        public byte? TypeFocused { get; set; }
        public string TypeApplicationName { get; set; }
        public string TypeFocusedName { get; set; }
        public DateTime? PapDateEnd { get; set; }
        public decimal? PapFuelExpense { get; set; }
        public DateTime? VstDate { get; set; }

        public string PpaObservation { get; set; }
        public Guid? UUID { get; set; }
    }
}
