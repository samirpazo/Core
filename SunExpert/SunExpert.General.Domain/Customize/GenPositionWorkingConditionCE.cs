namespace SunExpert.General.Domain
{
    public class GenPositionWorkingConditionCE
    {
        public int PwcID { get; set; }
        public int PstID { get; set; }
        public byte? TypeWorkingCondition { get; set; }
        public string TypeWorkingConditionText { get; set; }
        public string PwcDescription { get; set; }
        public byte? PwcStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int HasObservation { get; set; }
        public string PwcStatusDescription { get; set; }
    }
}
