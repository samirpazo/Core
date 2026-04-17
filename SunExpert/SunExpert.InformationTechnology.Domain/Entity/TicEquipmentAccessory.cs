using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentAccessory
    {
        public int EayID { get; set; }
        public int? CgeID { get; set; }
        public int EayAccessory { get; set; }
        public int EayBrand { get; set; }
        public int EayModel { get; set; }
        public string EaySerie { get; set; }
        public string EayObservation { get; set; }
        public int EayState { get; set; } //Estado Accesory
        public byte EayStatus { get; set; }
        public DateTime? EayDate { get; set; }
        public int EayTypeTenure { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        //public int? EayStateDevolution { get; set; }
        //public string AahObservation { get; set; }
    }
}
