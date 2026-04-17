using System;

namespace SunExpert.General.Domain.Entity
{
    public class GenObjectAlias
    {
        public int AlsID { get; set; }
        public byte TypeObject { get; set; } 
        public string AlsTableName { get; set; }
        public string AlsNameObj { get; set; }
        public string AlsAlias { get; set; }
        public int? DefID { get; set; }
        public byte? AlsStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
