using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest
{
    public class AssignHolidayMass
    {
        public int[] workers { get; set; }
        public DateTime HolidayDate { get; set; }
        public decimal HourQuantity { get; set; }
    }
}