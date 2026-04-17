using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingImportPalletHeaderCE
    {
        public string PalIDs { get; set; }
        public string PalShipmentNumber { get; set; }
        public string LoadingDate { get; set; }
        public string ContainerNumber { get; set; }
        public decimal? GrossWeight { get; set; }
        public string Temperature { get; set; }
        public string Booking { get; set; }
        public string CustomsSeal { get; set; }
        public string ShippingLine { get; set; }
        public string ShippingSeal { get; set; }
        public string VesselVoyage { get; set; }
        public string SunshineSeals { get; set; }
        public string POD { get; set; }
        public string StickersSeals { get; set; }
        public string ETD { get; set; }
        public string OtherSeals { get; set; }
        public string ETA { get; set; }
        public string ThermoregisterBrand { get; set; }
        public string ThermoregisterNumber { get; set; }
    }
}
