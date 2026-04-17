using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsUserSupplierCE
    {
        public int UsrID { get; set; }
        public string UsrUsername { get; set; }
        public string UsrEmail { get; set; }
        public string UsrPasswordHash { get; set; }
        public bool UsrIsActive { get; set; }
        public DateTime? UsrLastLogin { get; set; }
        public int? PrsID { get; set; }
        public int? AreID { get; set; }
        public int? CtrID { get; set; }
        public bool UsrChangePasswordOnNextLogin { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
        public Guid UUID { get; set; }
        public string ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string UsrStatus { get; set; } = "ACTIVE";
        public string UsrInviteToken { get; set; }
        public DateTime? UsrInviteTokenExpiration { get; set; }
    }
}
