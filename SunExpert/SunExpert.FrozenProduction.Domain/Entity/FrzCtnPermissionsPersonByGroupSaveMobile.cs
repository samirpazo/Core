using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnPermissionsPersonByGroupSaveMobile
    {

        public int PrsID { get; set; }
        public int PermissionType { get; set; }
        public DateTime PpgHour { get; set; }
        public int PpgMotive { get; set; }
        public int SecStatus { get; set; }
        public int UsrID { get; set; }


    }
}
