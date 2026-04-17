using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicFileFolder
    {

        public int FdrID { get; set; }
        public string FdrNameFolder { get; set; }
        public byte? TypeFileDrive { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


    }
}
