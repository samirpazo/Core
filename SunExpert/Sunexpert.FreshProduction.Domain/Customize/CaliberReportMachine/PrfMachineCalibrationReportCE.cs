using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfMachineCalibrationReportCE
    {
        //HORARIO DE TRABAJO
        public DateTime Fecha { get; set; }
        public string H_inicio { get; set; }
        public string H_fin { get; set; }
        public string H_no_reconocida { get; set; }
        public string H_rec_paradas { get; set; }
        public string H_trabajadas { get; set; }


        //CANTIDAD PERSONAL
        public int CANT_PERSONAS { get; set; }
        public int Total_MO_var { get; set; }
        public int Total_MO_muj { get; set; }
        public int Total_MOI { get; set; }
        public decimal Por_inasistencia { get; set; }

        //RATIOS PRODUCCION
        public decimal kg_hh { get; set; }
        public int Jb_H { get; set; }
        public int Meta_kg_hh { get; set; }
        public decimal por_utilizacion { get; set; }
        public decimal por_eficiencia { get; set; }
        public decimal por_productividad { get; set; }

        //ABASTECIMIENTO
        public string Variedad { get; set; }
        public int Jab_abas { get; set; }
        public decimal Kg_abas { get; set; }
        public decimal Cant_descarte { get; set; }
        public decimal Por_descarte { get; set; }
        public decimal por_rend { get; set; }

        //CALIBRADO
        public int CALIBRE { get; set; }
        public decimal USA_Mar { get; set; }
        public decimal EUR_Mar { get; set; }
        public decimal USA { get; set; }
        public decimal USA_ORG { get; set; }
        public decimal Keitt_USA { get; set; }
        public decimal Keitt_EUR { get; set; }
        public decimal AEREO { get; set; }
        public decimal TOTAL { get; set; }


        //HORARIO DE REPROCESO
        public string H_inicio_re { get; set; }
        public string H_fin_re { get; set; }
        public string H_no_reconocida_re { get; set; }
        public string H_Trabajadas { get; set; }


        //FILTROS
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public int TrnID { get; set; }
    }
}
