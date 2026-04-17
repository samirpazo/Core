using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Domain
{
    public class GenPositionCriticCE
    {
        public int PstID { get; set; }
        public string PstName { get; set; }
        public string LbrID { get; set; }
        public string PstAbbreviation { get; set; }
        public byte? TypePosition { get; set; }
        public int? PstCodeSunat { get; set; }
        public int? PstScireID { get; set; }
        public string PstObjective { get; set; }
        public byte? PstIsBascCritic { get; set; }
        public byte? PstIsBascCriticSST { get; set; }
        public byte? TypeOrgLevel { get; set; }
        public byte? PstFunctionalGroup { get; set; }
        public int? AreID { get; set; }
        public byte? PstDeparment { get; set; }
        public byte? PstIsPermanent { get; set; }
        public byte? PstMedical { get; set; }
        public byte? PstStatus { get; set; }
        public string TypeCriticName { get; set; }
        public string TypeCriticDescription { get; set; }


        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte TypeHierarchicalLevel { get; set; }
        public byte TypeOccupationalGroup { get; set; }

    }
}
