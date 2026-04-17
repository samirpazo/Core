using System;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicFileFolderDetailPermissionsFilter
    {
        public int? FdpID { get; set; }
        public int? FdlID { get; set; }
        public int? FdpUserID { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string tFdlID { get; set; } // archivos seleccionado
        public string fFdlID { get; set; } // archivos no seleccionados
    }
}
