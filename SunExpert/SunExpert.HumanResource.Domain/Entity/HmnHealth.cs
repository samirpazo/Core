using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnHealth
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
     public int? UsrUpdateID { get; set; }
     public virtual HmnWorkert HmnWorkert { get; set; }

    }
}
