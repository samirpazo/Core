using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicFileFolderDetailCE
    {
        public int FdlID { get; set; }
        public int FdrID { get; set; }
        public string FdrNameFolder { get; set; }
        public string FdlNameArchive { get; set; }
        public int UsrCreateID { get; set; }
        public string UsrCreateName { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? TypeFileDrive { get; set; }
        public byte? TypeArchive { get; set; }
        public int? FdpID { get; set; }
    }
}
