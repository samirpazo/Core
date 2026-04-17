using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Entity
{
    public class TltTask
    {
        public int TskID { get; set; }
        public int StrID { get; set; }
        public int? PrjID { get; set; }
        public string TskTitle { get; set; }
        public string TskDescription { get; set; }
        public DateTime? TskRequestDate { get; set; }
        public int? AreIDTask { get; set; }
        public int? PrsID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public int? TkpID { get; set; }
        public DateTime? TskDateBegin { get; set; }
        public DateTime? TskDateEnd { get; set; }
        public byte? TypeClasification { get; set; }
        public string FilePath { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TskStatus { get; set; }
        public byte? TskPaused { get; set; }
        public byte? TskPriority { get; set; }
        public byte? TypeTask { get; set; }
        public int? TpoID { get; set; }
    }
}
