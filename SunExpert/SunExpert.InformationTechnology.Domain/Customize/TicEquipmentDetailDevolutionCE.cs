using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentDetailDevolutionCE
    {
        public int EadID { get; set; }
        public int? EanID { get; set; }
        public int? CgeID { get; set; }
        public int? TdtID { get; set; }
        public DateTime? CgeDate { get; set; }
        public string CgeSerie { get; set; }
        public string CgeModelName { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string DedHelper2 { get; set; }
        public string CgeTypeAssignsName { get; set; }
        public string CgeBrandName { get; set; }
        public string TdtObservation { get; set; }
        public int? InDevolution { get; set; }
        public byte? TdtStatusDevolution { get; set; }
        public byte? TdtStatus { get; set; }
        public DateTime? TdTDateReplacement { get; set; }
        public DateTime? TdtDateDevolution { get; set; }
        public byte? SecStatus { get; set; }
    }
}
