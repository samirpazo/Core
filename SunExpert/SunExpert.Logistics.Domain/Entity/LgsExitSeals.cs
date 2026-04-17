using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsExitSeals
    {
        public int SlsID { get; set; }
        public int? DerID { get; set; }
        public string SlsCodeSeal { get; set; }
        public int? ReqID { get; set; }
        public int? DerNumLine { get; set; }
        public string ArtCode { get; set; }
        public string SlsContainer { get; set; }
        public string SlsOV { get; set; }
        public DateTime? SlsDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
