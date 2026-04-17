using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicTaskConditionCE
    {
        public int? TkcID { get; set; }
        public int? TskID { get; set; }
        public string TkcName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TkcIDT { get; set; }
        public string TkcIDF { get; set; }
        public int? TkcStatus {  get; set; }
    }
}
