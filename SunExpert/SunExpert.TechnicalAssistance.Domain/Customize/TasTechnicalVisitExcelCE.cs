using System;
using System.ComponentModel;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasTechnicalVisitExcelCE
    {
        [DisplayName("ID")]
        public int? TvID { get; set; }

        [DisplayName("FECHA")]
        public DateTime? TvDate { get; set; }

        [DisplayName("SUPERVISOR")]
        public string TvSupervisorName { get; set; }

        [DisplayName("PRODUCTOR")]
        public string PrdCardName { get; set; }

        [DisplayName("ID LOTE")]
        public int? FltID { get; set; }

        [DisplayName("LOTE")]
        public string FltName { get; set; }

        [DisplayName("TIPO VISITA")]
        public string TypeVisitName { get; set; }

        [DisplayName("FUNDO")]
        public string FagName { get; set; }

        [DisplayName("NOMBRE ZONA")]
        public string ZonName { get; set; }

        [DisplayName("SUB ZONA")]
        public string SzoName { get; set; }

        [DisplayName("CULTIVO")]
        public string TypeCultiveName { get; set; }

        [DisplayName("VARIEDAD")]
        public string VrtName { get; set; }

        [DisplayName("TIPO CULTIVO")]
        public string TypeCropName { get; set; }

        [DisplayName("ULTIMA VISITA")]
        public DateTime? LastVisitDate { get; set; }

        [DisplayName("DIA PROXIMA VISITA")]
        public string NextVisitDay { get; set; }



        [DisplayName("DIAS POR VENCER")]
        public int? DaysToExpire { get; set; }
    }
}
