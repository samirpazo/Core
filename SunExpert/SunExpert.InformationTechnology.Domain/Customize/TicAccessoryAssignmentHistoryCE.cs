using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicAccessoryAssignmentHistoryCE
    {
        public int AahcID { get; set; }
        public int EayID { get; set; }
        public int? EanID { get; set; }
        public int CgeID { get; set; }
        public int? EayStatus { get; set; } //Estado Devolución
        public string EayStatusDevolutionName { get; set; }
        public string CgeSerie { get; set; }
        public byte CgeStatus { get; set; } //Tinyint
        public string CgeStatusName { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string CgeBrandName { get; set; }
        public string CgeModelName { get; set; }
        public string EaySerie { get; set; }
        public int? EayState { get; set; } //Estado Accesorio
        public string EayStateName { get; set; }
        public string EayAccessoryName { get; set; }
        public string EayBrandName { get; set; }
        public string EayModelName { get; set; }
        public string AahObservation { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? DateDevolution { get; set; }
    }
}
