using System;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicTaskFilter
    {
        public byte IsAdmin { get; set; }
        public int? PrsID { get; set; }
        public int AreID { get; set; }
        public int TkpID { get; set; }
        public byte? TskPriority { get; set; }
        public byte? TskStatus { get; set; }
        //public  TskStatus { get; set; }
        public string Search { get; set; }
        public int StrID { get; set; }
        public int PrjID { get; set; }
        public int UsrID { get; set; }
        public int year { get; set; }
        public int month { get; set; }
        public byte? TypeTask { get; set; }
        public byte? TypeClasification { get; set; }

        //filter
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int TkpStatus { get; set; }

    }
}
