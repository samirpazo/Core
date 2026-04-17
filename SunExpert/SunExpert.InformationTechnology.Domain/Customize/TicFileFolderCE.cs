using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicFileFolderCE
    {

        public int FdrID { get; set; }
        public string FdrNameFolder { get; set; }
        public byte? TypeFileDrive { get; set; }
        public int UsrCreateID { get; set; }
        public string UsrCreateName { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }


    }
}
