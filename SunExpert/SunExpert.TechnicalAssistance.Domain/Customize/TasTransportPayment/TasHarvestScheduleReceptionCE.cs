using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasHarvestScheduleReceptionCE
    {
        public string HarvestScheduleNumber { get; set; }
        public string ScheduleDetailID { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public int NumberWeek { get; set; }
        public string ServiceType { get; set; }
        public string ProcessingPlant { get; set; }
        public string Origin { get; set; }
        public byte? PackerID { get; set; }
        public string Packer { get; set; }
        public string SenasaCode { get; set; }
        public string Producer { get; set; }
        public string FarmCode { get; set; }
        public string FarmName { get; set; }
        public string FarmAddress { get; set; }
        public string Certificate { get; set; }
        public string Certifications { get; set; }
        public int? ZoneID { get; set; }
        public string Zone { get; set; }
        public int? ZoneKM { get; set; }
        public string SubZone { get; set; }
        public string CropType { get; set; }
        public string Crop { get; set; }
        public byte? TypeCultive { get; set; }
        public string ZoneSupervisor { get; set; }
        public string HarvestSupervisor { get; set; }
        public string Destination { get; set; }
        public byte DestinationID { get; set; }
        public string Variety { get; set; }
        public int? CrateQuantity { get; set; }
        public string ForemenID { get; set; }
        public string ForemenDocumentNumber { get; set; }
        public string Foremen { get; set; }
        public int? Harvesters { get; set; }
        public string PlateID { get; set; }
        public string Plate { get; set; }
        public byte? TypeVehicle { get; set; }
        public string TypeVehicleName { get; set; }
        public byte? TypeVehicleBrand { get; set; }
        public string TypeVehicleBrandName { get; set; }
        public string RUC { get; set; }
        public string BusinessName { get; set; }
        public int? Capacity { get; set; }
        public int? CapacityMin { get; set; }
        public int? CapacityMax { get; set; }
        public string HarvestGuide { get; set; }
        public string ReferralGuide { get; set; }
        public string Status { get; set; }
        public string ProductionLot { get; set; }
        public string LotSequence { get; set; }
        public decimal? IntakeKg { get; set; }
        public decimal? NetWeight { get; set; }
        public string KgPerCrate { get; set; }
        public string GrossWeight { get; set; }
        public decimal? GuideWeight { get; set; }
        public int? TypeZonLocationID { get; set; }
        public string Locality { get; set; }
        public string MaterialsPlate { get; set; }
        public string MaterialsPlateID { get; set; }
        public byte? MaterialsPlateBrand { get; set; }
        public string MaterialsPlateBrandName { get; set; }
        public int? MaterialsPlateMin { get; set; }
        public int? MaterialsPlateMax { get; set; }
        public string MaterialsGuide { get; set; }
        public string CarrierGuide { get; set; }
        public string SunshineSeal { get; set; }
        public int? ActualCrates { get; set; }
        public string Observations { get; set; }
        public decimal? DiscardPercentage { get; set; }
        public decimal? TotalDiscardKg { get; set; }
        public decimal? TotalPaidKg { get; set; }
        public decimal? PriceUSD { get; set; }
        public string SupplierType { get; set; }
        public string ShipmentType { get; set; }
        public int? StaffTransportPlateID { get; set; }
        public string StaffTransportPlate { get; set; }
        public string StaffTransportRUC { get; set; }
        public string StaffTransportBusinessName { get; set; }
        public int? PymID { get; set; } //Registro Pago
    }
}
