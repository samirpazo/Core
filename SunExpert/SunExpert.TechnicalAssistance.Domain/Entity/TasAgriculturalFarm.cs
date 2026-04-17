using System;
using System.Text.Json;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAgriculturalFarm

    {
        //  [Key]
        public int FagID { get; set; }
        //public int? PrdID { get; set; }
        //public int PrsID { get; set; }  // FK DE PERSONA
        //public DateTime? FrcDateBegin { get; set; }  // FECHA QUE INICIÓ COMO RESPONSABLE DE COBRAR
        //public DateTime? FrcDateEnd { get; set; }  // FECHA QUE SE LE DIO DE BAJA COMO RESPONSABLE DE COBRAR
        //public byte? FrcStatus { get; set; }
        public string FagCodeOrganic { get; set; }
        public string FagCode { get; set; }         //CODIGO INTERNO DEL FUNDO
        public string FagName { get; set; }         //NOMBRE DEL FUNDO
        public string FagAddress { get; set; }      // DIRECCION
        public string FagPlotReference { get; set; } // REFERENCIA DE LA PARCELA
        public byte TypeCondition { get; set; }   //    ORGÁNICO O CONVENCIONAL , AQUÍ SE LE ENVÍA DIRECTMENTE 1 EN BD  
        public int? ZonID { get; set; } // ID DE TABLA ZONA
        public int? SzoID { get; set; } // ID DE TABLA SUB-ZONA
        public decimal? FagHectares { get; set; }   // HECTAREAS
        public byte? FagStatus { get; set; }
        public string FagLatitude { get; set; } // LATITUD
        public string FagLength { get; set; }   //LONGITUD
        public int? StrID { get; set; }   // ID DE TABLA SECTOR
        public int? SstrID { get; set; }   // ID DE TABLA SUB-SECTOR
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public JsonElement? FagGeom { get; set; } // GEOMETRÍA DEL FUNDO EN FORMATO GEOJSON
        public byte? TypePartner { get; set; } // Tipo de Socio
    }
}
