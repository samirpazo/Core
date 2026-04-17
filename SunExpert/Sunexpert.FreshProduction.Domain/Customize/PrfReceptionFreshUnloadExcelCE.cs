namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfReceptionFreshUnloadExcelCE
    {
        public string Num_Guia { get; set; }
        public string Fecha { get; set; }
        public string Placa { get; set; }
        public string QTD { get; set; }
        public int? Cantidad_Jabas { get; set; }
        public string Hora_Inicio_Descarga { get; set; }
        public string Hora_Fin_Descarga { get; set; }
        public int? Minutos_Descarga { get; set; }
        public int? Hora_Descarga { get; set; }
        public int? Ano { get; set; }
        public int? Semana { get; set; }
        public string Dia { get; set; }
        public string Intervalo_Hora { get; set; }
        public string Cuadrilla { get; set; }
        public int? Cantidad_Trabajadores { get; set; }
        public string Puerta_Descarga { get; set; }
        public decimal? Kilos_Descargados { get; set; }
        public decimal? Kilos_Hombre { get; set; }
        public byte? TypeDoll { get; set; }
        public string TypeDollName { get; set; }
    }
}
