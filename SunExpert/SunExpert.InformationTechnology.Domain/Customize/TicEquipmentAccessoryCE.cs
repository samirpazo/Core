using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentAccessoryCE
    {
        public int AahcID { get; set; }
        public int EayID { get; set; }
        public int? CgeID { get; set; }
        public int EayAccessory { get; set; }
        public int EayBrand { get; set; }
        public int EayModel { get; set; }
        public string EayAccessoryName { get; set; }
        public string EayObservation { get; set; }
        public string EayModelName { get; set; }
        public string EayBrandName { get; set; }
        public string EaySerie { get; set; }
        public int? EayState { get; set; } //Estado Accesorio
        public int EayStatusAssignament { get; set; }
        public string EayStateName { get; set; }
        public byte EayStatus { get; set; }
        public int? EayTypeTenure { get; set; }
        public string EayTypeTenureName { get; set; }
        public DateTime? EayDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
