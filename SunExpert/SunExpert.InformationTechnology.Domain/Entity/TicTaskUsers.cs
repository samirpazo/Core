using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicTaskUsers
    {
        public int TtuID { get; set; }
        public int TskID { get; set; }
        public int? PrsID { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
       // public virtual TicTask TicTask { get; set; }

    }
}
