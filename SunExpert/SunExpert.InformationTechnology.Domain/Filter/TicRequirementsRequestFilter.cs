using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicRequirementsRequestFilter
    {

        public int? RrID { get; set; }
        public DateTime? RequestDate { get; set; }
        public byte? TypeRequestingArea { get; set; }
        public byte? PrsIDRequesting { get; set; }
        public byte? PrsIDApproving { get; set; }
        public byte? PrsIDResponsible { get; set; }
        public string DescriptionRequirement { get; set; }
        public int? TkpID { get; set; }
        public byte? TypeSystemSunshine { get; set; }
        public byte? TypeRequest { get; set; }
        public byte? TypeRequirementPriority { get; set; }
        public byte? TypeTaskDevelopers { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? ImplementationDate { get; set; }
        public string Observation { get; set; }
        public int RrStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public string Attach1 { get; set; }


    }
}
