using System;
using System.Text.Json;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasFarmLot
    {
        public int FltID { get; set; }
        public int FagID { get; set; }
        public string FltCode { get; set; } //añadido 10/11/2021 - Karen     - CODIGO PARA QUE ALMACENE COD de lote
        public string FltName { get; set; } // NOMBRE DE LOTE
        public byte TypeCrop { get; set; }  // ORGÁNICO O CONVENCIONAL 
        public string FltCodeOrganic { get; set; } //añadido 11/11/2021 - Karen
        public int VrtID { get; set; }  // ID DE TABLA VARIEDAD
        public byte TypeCultive { get; set; }   // CULTIVO: MANGO, UVA, ETC
        public decimal FltHectares { get; set; }    // HECTAREAS
        public decimal FltVolume { get; set; }  // VOLUMEN
        public string FltObservation { get; set; }  // OBSERVACION
        public byte FltLevel { get; set; }  //NIVEL
        public int? FkFltID { get; set; }   //ID DE TABLA DE LOTE- HACE REFERENCIA ASI MISMO
        public int PrdID { get; set; }  // ID DE TABLA PRODUCTOR
        public int? FltPlants { get; set; } // NUM DE PLANTAS
        public decimal? FltFlow { get; set; }   // CAUDAL
        public int FltNLots { get; set; }   //NUM DE LOTES
        public string FltCodSenasa { get; set; } //añadido 12/11/2021- Karen
        public string FltSowingYear { get; set; }   //AÑO
        public byte FltStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; } //añadido 10/11/2021- Karen
        public int UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; } //añadido 10/11/2021
        public byte FltApproved { get; set; } //añadido 10/11/2021
        public string FltLatituded { get; set; } //añadido 10/11/2021
        public string FltLength { get; set; } //añadido 10/11/2021
        public decimal? FltCylinder { get; set; }
        public string FltDocSenasa { get; set; }
        public decimal FltHectaresFull { get; set; }    // HECTAREAS

        public int? FltProbabilityOfSale { get; set; }
        public int? FltReasonForNoSale { get; set; }
        public decimal? FltJabasPotential { get; set; }
        public decimal? FltDistance { get; set; }
        public JsonElement? FltGeom { get; set; } // GEOMETRÍA DEL LOTE EN FORMATO GEOJSON

    }
}
