using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnMassiveRecruitment
    {
        public int MrcID { get; set; }
        public int CmpID { get; set; }
        public string MrcUUID { get; set; }
        public byte MrcStatus { get; set; }
        public string MrcDescription { get; set; }
        public int UsrCreateID { get; set; }
    }
}
