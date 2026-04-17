namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicTaskBacklogFilter
    {
        public int TkpID { get; set; }
        public int? TskSprintID { get; set; }
        public int? TskParentID { get; set; }
        public byte? TypeTask { get; set; }
        public byte? TskPriority { get; set; }
        public byte? TskStatus { get; set; }
        public int? PrsID { get; set; }
        public byte IsAdmin { get; set; }
        public int UsrID { get; set; }
    }
}
