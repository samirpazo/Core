using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class SimpleGeoWktCE
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Nivel { get; set; }
        public int? FundoId { get; set; }
        public int? LoteId { get; set; }
        public string Wkt { get; set; }
        public string Color { get; set; }
    }
}