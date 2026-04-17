using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnScheduleDetailCE
    {
        public int SddID { get; set; }
        public int SdsID { get; set; }
        public byte? SddType { get; set; }
        public byte? SddDate { get; set; }
        public int SddMin { get; set; }
        public string SddHourBegin { get; set; }
        public string SddHourEnd { get; set; }
        public string SddTypeName { get; set; }
        public string SddDateName { get; set; }
        public string WorkingHoursType { get; set; }
        public string WorkingHoursBegin { get; set; }
        public string WorkingHoursExit { get; set; }
        public string TimeSlotType { get; set; }
        public string TimeSlotEntry { get; set; }
        public string TimeSlotExit { get; set; }
        public string BreakType { get; set; }
        public string BreakEntry { get; set; }
        public string BreakExit { get; set; }
        public string BreakfastType { get; set; }
        public int? Breakfast { get; set; }

    }
}
