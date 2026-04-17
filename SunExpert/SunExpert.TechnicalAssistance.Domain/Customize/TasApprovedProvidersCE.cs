using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasApprovedProvidersCE
    {
        public string Alias { get; set; }
        public int? FagID { get; set; }
        public string Proveedor { get; set; }
        public string NombreFundo { get; set; }
        public string TipoAprobacion { get; set; }
        public DateTime VigencialDel { get; set; }
        public DateTime VigenciaAl { get; set; }
        public byte? TypeCultive { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
    }
}
