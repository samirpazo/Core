using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class HydrothermalReportCE
    {
        //HORARIO DE TRABAJO 
        public DateTime Fecha { get; set; }
        public string TurnoName { get; set; }
        public string Hora_inicio { get; set; }
        public string Hora_fin { get; set; }
        public TimeSpan Horas_trabajadas { get; set; }


        //CANTIDAD PERSONAL 
        public int total_mod { get; set; }
        public int total_moi { get; set; }
        public decimal por_inasistencia_mod { get; set; }

        //RATIOS
        public int Jb_por_hora { get; set; }
        public TimeSpan horas_paradas { get; set; }
        public int Meta_jb_hr { get; set; }
        public decimal por_utilizacion { get; set; }
        public decimal por_eficiencia { get; set; }
        public decimal por_productividad { get; set; }

        //TRATAMIENTO CONVENCIONAL / ORGANICO
        public int Batch { get; set; }
        public int Num_tratamiento { get; set; }
        public int Num_jabas { get; set; }
        public decimal Kg_tratados { get; set; }


        //FILTROS
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte TypeTurn { get; set; }

    }
}
