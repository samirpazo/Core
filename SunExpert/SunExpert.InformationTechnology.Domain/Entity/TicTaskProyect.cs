using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicTaskProyect
    {
        public int TkpID { get; set; }
        // public int StrID { get; set; }
        //public int? PrjID { get; set; }
        public string TkpTitle { get; set; }
        public string TkpDescription { get; set; }
        //public int? PrsID { get; set; }
        //public int? UsrID { get; set; }
        public int? AreID { get; set; }
        //public int? PrsIDTraslate { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TkpStatus { get; set; }
        //public string TskReasonTraslate { get; set; }
        //public byte? TskPaused { get; set; }
        //public byte? TkpPriority { get; set; }

        public int? TypeProject { get; set; }
        public DateTime? TkpDateBegin { get; set; }
        public DateTime? TkpDateEnd { get; set; }
        public string TkpBusinessObjetive { get; set; }
        public string TkpRisk { get; set; }
        public string TkpImpact { get; set; }

    }
}
