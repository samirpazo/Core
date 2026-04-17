using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Domain.Entity
{
    public class ExtShipment
    {
        public int EspID { get; set; }
        public int DocEntry { get; set; }
        public string EspBusNameExporter { get; set; }
        public DateTime EspShippingDate { get; set; }
        public string EspAddressClient { get; set; }
        public string EspSealSunshine { get; set; } // precinto sunshine
        public string EspSealLine { get; set; } // precinto de linea
        public string EspAddressExporter { get; set; }
        public string EspTelfNumberExport { get; set; }
        public string EspTelfNumberClient { get; set; }
        public int DocNum { get; set; } // en observacion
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
        public TimeSpan EspHourLoad { get; set; }
        public string EspEntryTerminal { get; set; }
        public string EspUbigeoNumber { get; set; }
        public string EspProductUse { get; set; }
        public string EspDrawBack { get; set; }
        public string EspIssue { get; set; }
        public decimal EspTemperature { get; set; }
        public byte TypeCertification { get; set; }
        public byte EspState { get; set; }
        public byte SecStatus { get; set; }
        public string EspProductDescription { get; set; } // descripcion del producto 
        public string EspTariffHeading { get; set; } // Partida arancelaria
        public DateTime SecCreate { get; set; }
        public string EspFileDam { get; set; }
        public string EspFileBk { get; set; }
        public string EspFileBl { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }


        //campos para completar la carta de temperatura
        public byte? EspHumidity { get; set; }
        public byte? TypeVentilation { get; set; }
        public byte? EspColdTreatment { get; set; }
        public byte? EspControlAtmosphere { get; set; }
        public string EspTechnology { get; set; }
        public int EspCo2 { get; set; }
        public int EspO2 { get; set; }
        //end

        // Datos de shipmentNotifier 
        public virtual List<ExtShipmentNotifier> dataNotifiers { get; set; }
    }
}
