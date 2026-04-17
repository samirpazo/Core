using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPalletPrePackingCE
    {
        public int PckID { get; set; }
        public int? OrdID { get; set; }
        public string UwoCustomerID { get; set; }
        public string UwoCustomerName { get; set; }
        public int? PckShipmentNumber { get; set; }
        public DateTime? PckDate { get; set; }
        public int? PckQuantityBoxe { get; set; }
        public TimeSpan? PckInitialCharge { get; set; }
        public TimeSpan? PckFinCharge { get; set; }
        public string PckContainer { get; set; }
        public decimal? PckTemperatureSeteo { get; set; }
        public string PckSealCustom { get; set; }
        public string PckSealShiping { get; set; }
        public string PckSealSenasa { get; set; }
        public string PckSealBottle { get; set; }
        public string PckSealCable { get; set; }
        public string PckSticker { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public string PckTypeBoxe { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? PckState { get; set; }
        public byte? PckVerified { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }

        //nuevo campo
        public int? PckPrePackingNumber { get; set; }


        // CAMPOS NUEVOS DE LA TABLA
        // 
        public decimal? PckTempPallet01 { get; set; }
        public decimal? PckTempPallet02 { get; set; }
        public decimal? PckTempPallet03 { get; set; }
        public decimal? PckTempPulpa01 { get; set; }
        public decimal? PckTempPulpa02 { get; set; }
        public decimal? PckTempPulpa03 { get; set; }
        public decimal? PcktTempPromPulpa { get; set; }
        public string PckHumidity { get; set; }
        public string PckVentilation { get; set; }
        public string PckTermoRegisterPallet01 { get; set; }
        public string PckTermoRegisterPallet02 { get; set; }
        public byte? TypeConformity { get; set; }
        public string PckObservation { get; set; }
        public byte? TypeDocPrePac { get; set; }
        public string TypeDocPrePacName { get; set; }
        public string TypeDocPrePacStatus { get; set; }
        public byte? TypeDocSenasa { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeDocSenasaName { get; set; }
        public string TypeDocSenasaStatus { get; set; }

        public virtual List<PrfPalletPrePackingDetailCE> itemsDetail { get; set; }
    }
}
