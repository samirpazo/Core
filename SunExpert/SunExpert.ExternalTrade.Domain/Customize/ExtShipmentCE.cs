using System;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtShipmentCE
    {
        public int? EspID { get; set; }
        public int? DocEntry { get; set; }
        public string EspBusNameExporter { get; set; }
        public string EspContainer { get; set; }
        public DateTime? EspShippingDate { get; set; }
        public string EspAddressClient { get; set; }
        public string EspSealSunshine { get; set; } // precinto sunshine
        public string EspSealLine { get; set; } // precinto de linea
        public string EspAddressExporter { get; set; }
        public string EspTelfNumberExport { get; set; }
        public string EspTelfNumberClient { get; set; }
        public int? DocNum { get; set; } // en observacion
        public string EspPortLoading { get; set; }
        public string EspFinalDestination { get; set; }
        public string EspContacExport { get; set; }
        public string EspPortShipment { get; set; }
        public string EspRucExport { get; set; }
        public string EspPoClient { get; set; }
        public string EspFreightCondition { get; set; }
        public string EspPaymentMethod { get; set; }
        public string EspBankingEntity { get; set; }
        public string EspConsigneeVatTax { get; set; }
        public string EspTelNumConsignee { get; set; }
        public string EspContConsignee { get; set; }
        public string EspEmailConsignee { get; set; }
        public TimeSpan? EspHourLoad { get; set; }
        public string EspEntryTerminal { get; set; }
        public string EspUbigeoNumber { get; set; }
        public string EspProductUse { get; set; }
        public string EspDrawBack { get; set; }
        public string EspIssue { get; set; }
        public decimal? EspTemperature { get; set; }
        public byte? TypeCertification { get; set; }
        public byte? EspState { get; set; }
        public byte? SecStatus { get; set; }
        public string EspProductDescription { get; set; } // descripcion del producto 
        public string EspTariffHeading { get; set; } // Partida arancelaria
        public DateTime? SecCreate { get; set; }
        public string EspFileDam { get; set; }
        public string EspFileBk { get; set; }
        public string EspFileBl { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }


        // DATOS DE LA TABLA DE SAP 

        public string NumberBooking { get; set; } // numero de booking
        public string PortDestiny { get; set; } // puerto de destino 
        public string DepartureShip { get; set; } // nave de salida
        public DateTime? DepartureDate { get; set; } // fecha de salida
        public string ShippingLine { get; set; } // linea naviera aerolinea
        public string LogisticsOperator { get; set; } // operador ligistica / ag carga aerea
        public string CustBusinessName { get; set; } // razon social del cliente
        public Int16? CreditDays { get; set; } // dias de credito 
        public string ConsigneeCompanyName { get; set; } // razon social consignatario 
        public string ConsigneeAddress { get; set; } // direccion del consignatario
        public string LoadingPlace { get; set; } // lugar de carga 
        public DateTime? UploadDate { get; set; } // fecha de carga


        //archivos
        public int? EspLetterTemperature { get; set; }
        //fin de archivos


        //campos para completar la carta de temperatura
        public byte? EstHumidity { get; set; }
        public byte? TypeVentilation { get; set; }
        public byte? EstColdTreatment { get; set; }
        public byte? EstControlAtmosphere { get; set; }
        public string EstTechnology { get; set; }
        public int? EstCo2 { get; set; }
        public int? EstO2 { get; set; }
        //end

        public string typeShipment { get; set; } // tipo de embarque
        public string typeCurrency { get; set; } // tipo de moneda
        public DateTime? EstDepartureDate { get; set; } // Fecha estimada de salida
        public string FlightNumber { get; set; } // numero de vuelo o viaje
        public decimal? netWeight { get; set; } // peso neto 
        public decimal? grossWeight { get; set; } // peso bruto
        public string varietyName { get; set; } // variedad 
        public string losgisticOperator { get; set; } // operador losgistico
        public string customerName { get; set; } // nombre del cliente
        public decimal? numberBoxes { get; set; } // numero de cajas 
        public string consigneeCountry { get; set; } // pais del consignatario




        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }



    }
}
