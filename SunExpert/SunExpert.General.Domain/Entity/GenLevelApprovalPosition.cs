namespace SunExpert.General.Domain
{
    public partial class GenLevelApprovalPosition
    {
        public int LapID { get; set; }
        public int LvaID { get; set; }
        public int PstID { get; set; }
        public byte SecStatus { get; set; }

        //public virtual GenLevelApproval GenLevelApproval { get; set; }
        public virtual GenPosition GenPosition { get; set; }
    }
}
