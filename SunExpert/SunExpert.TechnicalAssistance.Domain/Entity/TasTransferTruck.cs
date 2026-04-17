using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasTransferTruck
    {
        public int TftID { get; set; }
        public string TftNumberGuideHarvest { get; set; }
        public string TftNumberGuideReferral { get; set; }
        public int VehIDTransfer { get; set; }
        public string VehPlateTransfer { get; set; }
        public string VehRucTransfer { get; set; }
        public string VehBusinessNameTransfer { get; set; }
        public string TftDriverTransfer { get; set; }
        public int VehIDToTransfer { get; set; }
        public string VehPlateToTransfer { get; set; }
        public string VehRucToTransfer { get; set; }
        public string VehBusinessNameToTransfer { get; set; }
        public string TftDriverToTransfer { get; set; }
        public int TftQuantityJaba { get; set; }
        public string TftObservation { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int VrtID { get; set; }
        public int ZonID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime TftDate { get; set; }
        public int HvsID { get; set; }
    }
}
