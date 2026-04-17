using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Domain.Entity
{
    public class GenParameterPermissionUser
    {
        public int PpsID { get; set; }
        public int PrmID { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
