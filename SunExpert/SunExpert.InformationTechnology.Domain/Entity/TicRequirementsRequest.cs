using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicRequirementsRequest
    {

        public int RrID { get; set; }
        public DateTime RequestDate { get; set; }
        public byte? TypeRequestingArea { get; set; }
        public int? PrsIDRequesting { get; set; }
        public int? PrsIDApproving { get; set; }
        public int? PrsIDResponsible { get; set; }
        public string DescriptionRequirement { get; set; }
        public int? TkpID { get; set; }
        public byte? TypeSystemSunshine { get; set; }
        public byte? TypeRequest { get; set; }
        public byte? TypeRequirementPriority { get; set; }
        public byte? TypeTaskDevelopers { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? ImplementationDate { get; set; }
        public string Observation { get; set; }
        public byte? RrStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string Attach1 { get; set; }


    }
}
