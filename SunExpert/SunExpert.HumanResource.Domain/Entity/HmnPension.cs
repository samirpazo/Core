using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnPension
    {
        public int PsnID { get; set; }
        public string CUSPP { get; set; }
        public DateTime? PsnBeginDate { get; set; }   
        public DateTime? PsnEndDate { get; set; }
        public string PsnAttach { get; set; }
        public byte? TypePensionRegimen { get; set; }
        public int WkrID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual HmnWorkert HmnWorkert { get; set; }
    }
}
