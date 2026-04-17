using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfBrixCE
    {
        public int BrxID { get; set; }
        public int RcfID { get; set; }
        public string BrxBrixMin { get; set; }
        public string BrxBrixMax { get; set; }
        public int NtpIDForeman { get; set; }
        public int BrxNumberJabas { get; set; }
        public byte? UnitMeasurement { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //Datos para color por variedad
        public int? VrtID { get; set; }
        public int? BxcID { get; set; }
        public string BxcColorHexadecimal { get; set; }
        public string BxcColorDescription { get; set; }



        public byte TypeCultive { get; set; }
        public string DctgDescription { get; set; }

        public byte? BrxVb { get; set; }

        public virtual List<PrfBrixDetailCE> DataBrixDetail { get; set; }
        public virtual List<PrfBrixColorDetailCE> DataBrixColorDetail { get; set; }

    }
}
