using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfWeighedByBatchCE
    {



        public int WpbID { get; set; }
        public int RcfID { get; set; }
        public string RcfCode { get; set; }
        public int? RcfGngID { get; set; }
        public byte WpbNumberPallet { get; set; } //Numero de Pallet
        public int WpbJabasQuantity { get; set; } //Cantidad de Jabas
        public decimal WpbWeightPallet { get; set; } //Peso Pallet
        public decimal WpbWeightJaba { get; set; } //Peso Jaba
        public decimal WpbWeightGross { get; set; } //Peso Bruto
        public decimal WpbWeightNet { get; set; } //Peso Neto
        public decimal WpbWeightAverageJaba { get; set; } //Peso Promedio Jaba
        public byte TypeDoor { get; set; } //Puerta
        public string TypeDoorName { get; set; }
        public DateTime WpbDate { get; set; }
        public byte WpbInProcess { get; set; }
        public byte SecStatus { get; set; }
        public string WpbYuliano { get; set; }

        public int? xCount { get; set; }

        public byte TypeReception { get; set; } // si es cosecha o acopio 




        //PARA LO NUEVO IMPRESIÓN DE CONGELADO
        public int? FltID { get; set; }
        public string TypeZonLocationName { get; set; }
        public int? WpbCorrelative { get; set; }

        public string TypeChargeName { get; set; }
        public string Certificate { get; set; }
        public int TotalJabas { get; set; }









        //public int WbbID { get; set; }
        ////public int MarID { get; set; } // antiguo ID de la relacion
        //public int RcfID { get; set; } // nuevo ID de la tabla de referencia

        //public DateTime WbbDate { get; set; }
        //public int WbbAmountJabasReceived { get; set; }
        //public int WbbAmountJabasWeigh { get; set; }
        //public float WbbstretcherWeight { get; set; }
        //public float WwbGrossWeight { get; set; }
        //public float WbbNetWeight { get; set; }
        //public int HvsNumber { get; set; }

        //public float WbbAveWeightJabafruit { get; set; }
        //public DateTime SecCreate { get; set; }
        //public DateTime SecUpdate { get; set; }
        //public int UsrCreateID { get; set; }
        //public int UsrUpdateID { get; set; }
        //public byte SecStatus { get; set; }
        //public byte WbbStatus { get; set; }
        //public float WbbNetoWeightJabas { get; set; }

        //public int HvsID { get; set; } // numero de programacion de cosecha
        //public int? FrmID { get; set; } // Capataz
        //public int PrdID { get; set; } // id de productor 
        //public string RcfName { get; set; } // nombre del 
        //public string RcfNumberHarvestGuide { get; set; } // numero de guia de cosecha


        //// datos extras 
        ////public byte TypeCultive { get; set; }
        ////public byte TypeCrop { get; set; }
        //public string TypeCultiveName { get; set; }
        //public string TypeCropName { get; set; }
        //public int VrtID { get; set; }
        //public string FltName { get; set; }
        //public string VrtDescription { get; set; }
        //public string PrdCardName { get; set; }

    }
}
