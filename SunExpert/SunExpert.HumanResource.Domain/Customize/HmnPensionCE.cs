using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnPensionCE
    {
        public int PsnID { get; set; }
        public string CUSPP { get; set; }
        public DateTime? PsnBeginDate { get; set; }
        public DateTime? PsnEndDate { get; set; }
        public byte? SecStatus { get; set; }
        public byte? TypePensionRegimen { get; set; }
        public string TypePensionRegimenName { get; set; }
        public string PsnAttach { get; set; }
        public int WkrID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual HmnWorkertCE WorkertCE { get; set; }
    }
}
