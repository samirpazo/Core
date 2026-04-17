namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicEquipmentAccessoryFilter
    {
        public string Search { get; set; }
        public int? EayAccessory { get; set; }
        public int? EayID { get; set; }
        public int? CgeID { get; set; }
        public int? EayOnlyAvailable { get; set; }
        public int? OnlyAsigned { get; set; }
    }
}