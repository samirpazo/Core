using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenAreaCE
    {
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public string AreAcronym { get; set; }
        public string AreAbbreviation { get; set; }
        public byte? TypeArea { get; set; }
        public int? PstManagerID { get; set; }
        public int? PstBossID { get; set; }
        public int? AreParentID { get; set; }
        public byte? AreStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string IdScire { get; set; }
        public string IdScireName { get; set; }

        //public String DeparmentName { get; set; }
        public String BossName { get; set; }
        public String TypeAreName { get; set; }
        public string AreParentName { get; set; }
        public String ManagerName { get; set; }
        public int? PstResponsibleID { get; set; }
        public string ResponsibleName { get; set; }
    }
}
