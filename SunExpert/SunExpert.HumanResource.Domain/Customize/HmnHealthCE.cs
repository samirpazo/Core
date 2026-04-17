using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnHealthCE
    {
        public int HthID { get; set; }
        public int? HthScireID { get; set; }
        public int WkrID { get; set; }
        public byte? TypeHealthRegimen { get; set; }
        public byte? TypeCompany { get; set; }
        public DateTime? HthStartDate { get; set; }
        public DateTime? HthEndDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public string TypeHealthRegimenName { get; set; }
        public string TypeCompanyName { get; set; }
        
        public virtual HmnWorkertCE WorkertCE { get; set; }
    }
}
