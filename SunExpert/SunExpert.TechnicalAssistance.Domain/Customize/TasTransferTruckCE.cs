using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasTransferTruckCE
    {
        public int TftID { get; set; }
        public string TftNumberGuideHarvest { get; set; }
        public string TftNumberGuideReferral { get; set; }
        public int? VehIDTransfer { get; set; }
        public string VehPlateTransfer { get; set; }
        public string VehRucTransfer { get; set; }
        public string VehBusinessNameTransfer { get; set; }
        public string TftDriverTransfer { get; set; }
        public int? VehIDToTransfer { get; set; }
        public string VehPlateToTransfer { get; set; }
        public string VehRucToTransfer { get; set; }
        public string VehBusinessNameToTransfer { get; set; }
        public string TftDriverToTransfer { get; set; }
        public int? TftQuantityJaba { get; set; }
        public string TftObservation { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public int? ZonID { get; set; }
        public string ZonName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? TftDate { get; set; }
        public int? HvsID { get; set; }
        public int? RcfID { get; set; }
        public string TrcMounth { get; set; }
        public int? TrcWeek { get; set; }
        public DateTime? TrcDateReception { get; set; }
        public byte? TypeCoste { get; set; }
        public string TypeCosteName { get; set; }
        public string TrcPlate { get; set; }
        public int? BslID { get; set; }
        public string BslName { get; set; }
        public string CceID { get; set; }
        public string CsaAccount { get; set; }
        public byte? TypeModel { get; set; }
        public int? TrcDistance { get; set; }
        public int? TrcRange { get; set; }
        public int? TrcJabasHarvestedAditional { get; set; }
        public byte? TypeCharge { get; set; }
    }
}
