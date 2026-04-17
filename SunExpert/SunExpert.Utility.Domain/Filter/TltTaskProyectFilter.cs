using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Filter
{
    public class TltTaskProyectFilter
    {
        public byte IsAdmin { get; set; }
        public int AreID { get; set; }
        public byte? TkpStatus { get; set; }
        public string Search { get; set; }
        public int year { get; set; }
        public int month { get; set; }
        public int UsrCreateID { get; set; }
    }
}
