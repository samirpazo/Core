using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnOrganizationLevelCE
    {
        public int? OrgID { get; set; }
        public int PstID { get; set; }
        public string PstName { get; set; }
        public string Workers { get; set; }
        public int? AreID { get; set; }
        public byte? TypeOrgLevel { get; set; }
        public byte? PstIsPermanent { get; set; }
        public int? PstParentID { get; set; }
        public byte? OrgIsAsistent { get; set; }
        public byte? OrgJump { get; set; }
        public byte SecStatus { get; set; }
        public virtual List<HmnOrganizationLevelCE> GenPositionChild { get; set; }
        public virtual HmnOrganizationLevelCE GenPositionParent { get; set; }
        public byte? TypeArea { get; set; }
        public string AreName { get; set; }
    }
}

