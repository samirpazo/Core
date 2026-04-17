using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicTaskCondition
    {

        public int? TkcID { get; set; }
        public int? TskID { get; set; }
        public string TkcName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? TkcStatus { get; set; }
        public bool TkcRequired { get; set; }
        public bool TkcValidated { get; set; }
        public int? UsrValidateID { get; set; }
        public DateTime? SecValidate { get; set; }
    }
}
