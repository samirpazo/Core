using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicEquipmentLicenseFilter
    {
        public string Search { get; set; }
        public int? CgeID { get; set; }
        public int? TelID { get; set; }
        public int? TelEdition { get; set; }
        public int? TelAcquisition { get; set; }
        public int? TelCycle { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}