using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPalletPrePacking
    {
        public int PckID { get; set; }
        public int OrdID { get; set; }
        public string UwoCustomerID { get; set; }
        public int PckShipmentNumber { get; set; }
        public int? PckQuantityBoxe { get; set; }
        public DateTime? PckInitialCharge { get; set; }
        public DateTime? PckFinCharge { get; set; }
        public string PckContainer { get; set; }
        public decimal? PckTemperatureSeteo { get; set; }
        public string PckSealCustom { get; set; }
        public string PckSealShiping { get; set; }
        public string PckSealSenasa { get; set; }
        public string PckSealBottle { get; set; }
        public string PckSealCable { get; set; }
        public string PckSticker { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<PrfPalletPrePackingDetail> itemsDetail { get; set; }

        //DATOS AGREGADOS PACKING LIST
        public decimal? PckTempPallet01 { get; set; }
        public decimal? PckTempPallet02 { get; set; }
        public decimal? PckTempPallet03 { get; set; }
        public decimal? PckTempPulpa01 { get; set; }
        public decimal? PckTempPulpa02 { get; set; }
        public decimal? PckTempPulpa03 { get; set; }
        public decimal? PcktTempPromPulpa { get; set; }
        public string PckHumidity { get; set; }
        public string PckVentilation { get; set; }
        public int? PckQuantityFilter { get; set; }
        public string PckTermoRegisterPallet01 { get; set; }
        public string PckTermoRegisterPallet02 { get; set; }
        public byte? TypeConformity { get; set; }
        public string PckObservation { get; set; }

        //nuevo campo
        public int PckPrePackingNumber { get; set; }
        //fin de nuevos campos
        public string UwoCustomerName { get; set; }
        public byte? TypeDestiny { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? IsAggrementPrePacking { get; set; }
        public byte? PckVerified { get; set; }

    }
}
