using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentCE
    {
        public int CgeID { get; set; }
        public byte? CgeTypeEquipment { get; set; }
        public byte? CgeTypeAssigns { get; set; }
        public string DedHelper2 { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string CgeTypeAssignsName { get; set; }
        public int CgeBrand { get; set; }
        public int? CgeTypeTenure { get; set; }
        public string CgeTypeTenureText { get; set; } //Leyner
        public string CgeBrandName { get; set; }
        public string CgeModelName { get; set; }
        public string CgeStatusName { get; set; }
        public string NtpFullName { get; set; }
        public string NtpFullNameLast { get; set; }  //Leyner
        public DateTime? SecCreate { get; set; }  //Leyner
        public DateTime? SecCreateLast { get; set; }  //Leyner
        public string ConditionAssignamentLast { get; set; } //Leyner
        public string AreName { get; set; }
        public string EanZoneName { get; set; }
        public string CgeSerieNameAnt { get; set; }
        public string CgeTypeEquipmentNameAnt { get; set; }
        public int CgeModel { get; set; }
        public int? CgeIDAnt { get; set; }
        public string CgeSerie { get; set; }
        public byte CgeAssigns { get; set; }
        public string CgeHostname { get; set; }
        public string CgeAnydesk { get; set; }
        public byte? CgeStatus { get; set; }
        public DateTime? CgeDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? AssignmentCount { get; set; } //Leyner
        public string StatusAssignment { get; set; } //Leyner

    }
}
