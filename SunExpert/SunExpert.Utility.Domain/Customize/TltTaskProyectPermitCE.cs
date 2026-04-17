using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltTaskProyectPermitCE
    {
        public int? TppID { get; set; }
        public int? TkpID { get; set; }
        public int? UsrID { get; set; }
        public int? PrsID { get; set; }
        public string UsrName { get; set; }
        public string WorkerName { get; set; }
        public byte? TypeNivelUsr { get; set; }
        public string NameTypeNivelUsr { get; set; }
    }
}
