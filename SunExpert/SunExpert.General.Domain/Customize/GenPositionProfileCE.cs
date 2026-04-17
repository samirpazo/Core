namespace SunExpert.General.Domain
{
    public class GenPositionProfileCE
    {
        public int PprID { get; set; }
        public int? PstID { get; set; }
        public int TypeProfile { get; set; }
        public string TypeProfileText { get; set; }
        public string PprDescription { get; set; }
        public string PprMinMaxDescription { get; set; }
        public byte? PprMinMax { get; set; }
        public byte? SecStatus { get; set; }
        public byte? PprStatus { get; set; }
        public int? GroupID { get; set; }
        public string GroupText { get; set; }
        public byte? PprQualificationValue { get; set; }
        public string PprQualificationDescription { get; set; }
        public string one { get; set; }
        public string two { get; set; }
        public string three { get; set; }
        public string four { get; set; }
        public int HasObservation { get; set; }
        public string PprStatusDescription { get; set; }
    }
}
