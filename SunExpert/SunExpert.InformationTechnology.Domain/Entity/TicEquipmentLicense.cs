using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentLicense
    {
        public int TelID { get; set; }
        public int? CgeID { get; set; }
        public int TelLicence { get; set; }
        public string TelSerial { get; set; }
        public int TelEdition { get; set; }
        public DateTime? TelStartDate { get; set; }
        public DateTime? TelExpirationDate { get; set; }
        public string TelObservation { get; set; }
        public byte? TelStatus { get; set; }
        public string TelEmail { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        //public int? TelPlan { get; set; }
        public int? TelCycle { get; set; }
        public int? TelAcquisition { get; set; }
        public int TelQuantityUsers { get; set; }
        public decimal? TelPrice { get; set; }
        public int? TelCurrency { get; set; }

        public virtual List<TicLicenseHistory> TicLicenseHistories { get; set; }
    }
}
