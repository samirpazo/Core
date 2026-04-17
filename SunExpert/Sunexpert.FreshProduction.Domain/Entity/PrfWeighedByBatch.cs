namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfWeighedByBatch
    {
        public int WpbID { get; set; }
        public int RcfID { get; set; }
        public int? RcfGngID { get; set; }
        public int WpbJabasQuantity { get; set; } //Cantidad de Jabas
        public decimal WpbWeightPallet { get; set; } //Peso Pallet
        public decimal WpbWeightJaba { get; set; } //Peso Jaba
        public decimal WpbWeightGross { get; set; } //Peso Bruto
        public decimal WpbWeightNet { get; set; } //Peso Neto
        public decimal WpbWeightAverageJaba { get; set; } //Peso Promedio Jaba
        public byte TypeDoor { get; set; } //Puerta
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte TypeShip { get; set; } // si es cosecha o acopio 




        //public int WbbID { get; set; } // codigo de tabla llave primaria
        ////public int MarID { get; set; } // antiguo ID tabla MaterialReception
        //public int RcfID { get; set; } // nuevo ID de la tabla de referencia (tabla de reception)
        //public DateTime? WbbDate { get; set; } // fecha 


        //public int WbbAmountJabasReceived { get; set; } 
        //public int WbbAmountJabasWeigh { get; set; } 
        //public float WbbstretcherWeight { get; set; }
        //public float WwbGrossWeight { get; set; }
        //public float WbbNetWeight { get; set; } 
        //public int HvsNumber { get; set; } // numero de programacion de cosecha
        //public float WbbAveWeightJabafruit { get; set; } // peso promedio de jaba con fruta 


        //public DateTime? SecCreate { get; set; } // para saber cuando se ha creado 
        //public DateTime? SecUpdate { get; set; } // para saber cuando se ha modificado
        //public int UsrCreateID { get; set; } // captura el id del usuario que ha creado el registro
        //public int? UsrUpdateID { get; set; } // captura el id del usuario que actualizado el registro
        //public byte SecStatus { get; set; } // captura la eliminacion logica 
        //public byte WbbStatus { get; set; } // se agrega la definicion 
        //public float WbbNetoWeightJabas { get; set; }


        //public virtual List<PrfDetailWeighedByBatch> DataDetailWeighedByBatch { get; set; }
    }
}
