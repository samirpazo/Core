using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Entity
{
    public class TltTaskProyect
    {
        public int TkpID { get; set; }
        public string TkpTitle { get; set; }
        public string TkpDescription { get; set; }
        public int? AreID { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TkpStatus { get; set; }
    }
}
