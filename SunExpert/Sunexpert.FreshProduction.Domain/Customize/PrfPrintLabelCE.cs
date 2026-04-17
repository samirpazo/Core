using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfPrintLabelCE
    {
        public int? PrlID { get; set; } //ID TABLA
        public int? SppID { get; set; } //ID ABASTECIMIENTO
        public int? TrnID { get; set; } //ID TURNO
        public int? WkrID { get; set; } // ID TRABAJADOR, ID CONTRATO
        //Para el paginado descripción
        public string TrnDescription { get; set; }
        public string Packer { get; set; }

        //Listado de Para Impresion de Etiquetas Prueba

        public int? RcfID { get; set; }
        public decimal? LppWeightAverageLot { get; set; }
        public int? LppQuantityJaba { get; set; }
        public string RcfCode { get; set; }
        public string TypeZonLocationName { get; set; }
        //public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public string TcDescription { get; set; }
        public int? xCount { get; set; }
        public decimal? PldWeight { get; set; }
        public int? FagID { get; set; }
        public decimal? restante { get; set; }
        public DateTime? SpdDate { get; set; }

        public DateTime? SecCreate { get; set; }

    }
}
