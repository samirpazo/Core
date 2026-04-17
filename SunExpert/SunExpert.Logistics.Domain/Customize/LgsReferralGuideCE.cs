using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsReferralGuideCE
    {
        public int RegID { get; set; }
        public byte? RegSerieID { get; set; }
        public byte? TypeAreGuide { get; set; }
        //public DateTime BeginTranlateDate { get; set; }
        public DateTime RegDate { get; set; }
        public byte TypeDocumentDestination { get; set; }
        public string TypeDocumentDestinationCode { get; set; }
        public string RegDocumentNumberDestination { get; set; }
        public string RegBusinessNameDestination { get; set; }
        public string RegStartPointAddressDestination { get; set; }
        public string RegUnitMeasurementCargo { get; set; }
        public byte? TypeUnitMeasurement { get; set; }
        public byte? RegState { get; set; }
        public string RegStateName { get; set; }
        public string RegStateColor { get; set; }
        public decimal? RegGrossWeightCargo { get; set; }
        public decimal? RegNetWeightCargo { get; set; }
        public string DptIDArrivalPoint { get; set; }
        public string PrvIDArrivalPoint { get; set; }
        public string DtrIDArrivalPoint { get; set; }
        public string RegAddressArrivalPoint { get; set; }
        public byte? TypeStartPoint { get; set; }
        public string DptIDStartPoint { get; set; }
        public string PrvIDStartPoint { get; set; }
        public string DtrIDStartPoint { get; set; }
        public string RegAddressStartPoint { get; set; }
        public byte? TypeTransport { get; set; }
        public string RegBrandTransport { get; set; }
        public string RegPlateTransport { get; set; }
        public string RegDriverLicenceTransport { get; set; }
        public string RegConstancyInscripcionTransport { get; set; }
        public byte RegTypeDocumentTransport { get; set; }
        public string RegTypeDocumentTransportCode { get; set; }
        public string RegDocumentNumberTransport { get; set; }
        public string RegNamesDriver { get; set; }
        public string RegLastNameDriver { get; set; }
        public string RegRucTransport { get; set; }
        public string RegBusinessNameTransport { get; set; }
        public DateTime RegDateDeliveryTransport { get; set; }
        public string RegObservation { get; set; }
        public byte TypeTransferReason { get; set; }
        public string RegOtherMotive { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? DocEntry { get; set; }
        public string DocNum { get; set; }

        public byte? RegTypeContainer1 { get; set; }
        public string RegNumberContainer1 { get; set; }
        public string RegSealContainer1 { get; set; }
        public byte? RegTypeContainer2 { get; set; }
        public string RegNumberContainer2 { get; set; }
        public string RegSealContainer2 { get; set; }
        public int? RegNumberLumpsPallet { get; set; }

        public virtual List<LgsReferralGuideDetailCE> LgsReferralGuideDetails { get; set; }
        public virtual List<LgsReferralGuideRelatedDocumentCE> LgsReferralGuideRelatedDocuments { get; set; }


        public string TypeTransferReasonName { get; set; }
        public string RegUnitMeasurementCargoName { get; set; }

        public string RegSerie { get; set; }
        public string RegNumber { get; set; }

        public string TypeAreGuideName { get; set; }
        public string TypeTransferReasonCode { get; set; }
        public string Ubigeo { get; set; }

        //filtros
        public int? UsrID { get; set; }
        public string TypeTransferReasonIdentificador { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte? TypeGuide { get; set; }

        public string UbigeousStartPoint { get; set; }
        public string UbigeousArrivalPoint { get; set; }
        public string RespFacele { get; set; }
        public string DptIDStartPointName { get; set; }
        public string PrvIDStartPointName { get; set; }
        public string DtrIDStartPointName { get; set; }
        public string DptIDArrivalPointName { get; set; }
        public string PrvIDArrivalPointName { get; set; }
        public string DtrIDArrivalPointName { get; set; }
        public int? AreID { get; set; }

        public string RegStablishmentCodeArrival { get; set; }
        public string RegStablishmentCodeStart { get; set; }
        public byte? TypeShipment { get; set; }
        public byte? TypeAirport { get; set; }
        public string RegCodeAirport { get; set; }
        public string RegNameAirport { get; set; }
        public string TypeTransferReasonCodeName { get; set; }

        public string NpdFullNameDriver { get; set; }
        public string NpdDocumentNumberDriver { get; set; }
        public string NpdLastNameDriver { get; set; }
        public string NpdNameDrive { get; set; }
        public byte? RegTransferPT { get; set; }
        public string RegSafetyKit { get; set; }
        public string RegSealCode { get; set; }
        public DateTime? RegDatePortal { get; set; }
    }
}
