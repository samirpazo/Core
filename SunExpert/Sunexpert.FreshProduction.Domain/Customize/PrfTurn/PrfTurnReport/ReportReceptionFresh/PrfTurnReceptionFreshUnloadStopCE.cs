using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnReceptionFreshUnloadStopCE
    {
        public int RfsID { get; set; }
        public int RfsWeek { get; set; }
        public DateTime? RfsDate { get; set; }
        public string RfsDay { get; set; }
        public TimeSpan? RfsDateBegin { get; set; }
        public TimeSpan? RfsDateEnd { get; set; }
        public TimeSpan? RfsDuartion { get; set; }
        public string RftGang { get; set; }
        public string RstName { get; set; }
        public int? RftWorker { get; set; }
    }
}
