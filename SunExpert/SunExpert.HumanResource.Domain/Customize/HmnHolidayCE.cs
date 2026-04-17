using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnHolidayCE
    {
        public int HldId { get; set; }
        public DateTime HldDate { get; set; }
        public string HldDescription { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public byte? TypeHoliday { get; set; }
        public string TypeHolidayName { get; set; }
    }
}
