using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicTask
    {
        public int TskID { get; set; }
        public int StrID { get; set; }
        public int? PrjID { get; set; }
        public string TskTitle { get; set; }
        public string TskDescription { get; set; }
        public int? PrsID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public int? TkpID { get; set; }
        public DateTime? TskDateBegin { get; set; }
        public DateTime? TskDateEnd { get; set; }
        public byte? TypeClasification { get; set; } = 1;
        public string FilePath { get; set; }
        public byte? SecStatus { get; set; } = 1;
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TskStatus { get; set; }
        public byte? TskPaused { get; set; }
        public byte? TskPriority { get; set; } = 1;
        public byte? TypeTask { get; set; } = 1;
        public int? TpoID { get; set; }
        public byte? TskCriticality { get; set; }
        public DateTime? TskRequestDate { get; set; }
        public int? AreIDTask { get; set; }
        public int? PrsIDAttended { get; set; }
        public TimeSpan? TskTimeRequired { get; set; }
        public byte? TskValidateRequiredTime { get; set; }
        public int? TskParentID { get; set; }
        public decimal? TskStoryPoints { get; set; } = 0;
        public byte? TskComplexity { get; set; }
    }
}
