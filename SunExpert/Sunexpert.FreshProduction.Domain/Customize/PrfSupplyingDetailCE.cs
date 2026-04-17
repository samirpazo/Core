using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfSupplyingDetailCE
    {
        public int SpdID { get; set; } // llave primaria 
        public int? SppID { get; set; } // llave primaria de la cabecera 
        public int? LppID { get; set; }
        public int? LlpID { get; set; }
        public int? RcfID { get; set; } // LLAVE PRIMARIA DEL LOTE
        public string RcfIDName { get; set; } // LLAVE PRIMARIA DEL LOTE
        public byte? LppState { get; set; }
        public byte? TypeDestiny { get; set; }
        public int? SpdQuantityJaba { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        //public DateTime SecUpdate { get; set; }



        public string VrtDescription { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypePalletName { get; set; }

        public int? xCount { get; set; }

        //public int LppQuantityJaba { get; set; }


        //campos de filtrado 
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public byte? caliberFilter { get; set; }
        //public byte? TypeDestiny { get; set; }

        //nuevos carlos
        public int? ScfID { get; set; }
        public string ScfCode { get; set; }
        //fin

        public int? IsTransfer { get; set; }

        public byte? TypeCrop { get; set; }
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public string TypeZonLocationName { get; set; }

    }
}
