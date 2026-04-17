using SunExpert.InformationTechnology.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentLicenseCE
    {
        public int TelID { get; set; }
        public int? CgeID { get; set; }
        public int TelLicence { get; set; }
        public string TelSerial { get; set; }
        public int TelEdition { get; set; }
        public DateTime? TelStartDate { get; set; }
        public DateTime? TelExpirationDate { get; set; }
        public string TelObservation { get; set; }
        public string TelEmail { get; set; }
        public byte? TelStatus { get; set; }
        public string TelStatusLicence { get; set; } //Leyner
        public string CgeTypeEquipmentName { get; set; } //Leyner
        public string CgeBrandName { get; set; } //Leyner
        public string CgeModelName { get; set; } //Leyner
        public string CgeSerie { get; set; } //Leyner
        public string TelLicenceName { get; set; }
        public string TelEditionName { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        //public int? TelPlanName { get; set; }
        public int? TelCycle { get; set; }
        public string TelCycleName { get; set; }
        public int? TelAcquisition { get; set; }
        public string TelAcquisitionName { get; set; }
        public int? TelQuantityUsers { get; set; }
        public decimal? TelPrice { get; set; }
        public int? TelCurrency { get; set; }
        public string TelCurrencyName { get; set; }
        public string TelCurrencySymbol { get; set; }
        public string TelCurrencyAbrev { get; set; }
        public int DevicesConnected { get; set; }

        public virtual List<TicLicenseHistory> TicLicenseHistories { get; set; }
    }
}
