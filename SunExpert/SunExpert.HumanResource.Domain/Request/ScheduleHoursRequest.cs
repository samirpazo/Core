using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.HumanResource.Domain.Request
{
    public class ScheduleHoursRequest
    {
        [Required]
        public int CacheID  { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime? HLAB_SddHourBegin { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        public DateTime? HLAB_SddHourEnd { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? HREF_SddHourBegin { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? HREF_SddHourEnd { get; set; }
        public int RequestID { get; set; }
    }
}
