using SunExpert.InformationTechnology.Domain.Entity;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    [NotMapped]
    public class TicSprintCE : TicSprint
    {

        public List<TicTaskCE> Tasks { get; set; }
        //public int? TaskCount { get; set; }
        //public int? CompletedTaskCount { get; set; }
        //public decimal? HotfixPoints { get; set; }
        //public int? UsrUpdateID { get; set; }
        //public DateTime? SecCreate { get; set; }
        //public DateTime? SecUpdate { get; set; }
    }
}
