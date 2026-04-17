using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleSaleProgramCE
    {
        public int SpgID { get; set; }
        public string SpgCustomerID { get; set; }
        public string SpgCustomerName { get; set; }
        public byte? TypeDestinity { get; set; }
        public string TypeDestinityName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtDescription { get; set; }
        public decimal? SpgTotal { get; set; }
        public DateTime? SpgDateBegin { get; set; }
        public DateTime? SpgDateEnd { get; set; }
        public int? SpgWeek { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual List<SleSaleProgramDetailCE> SleSaleProgramDetails { get; set; }


        //nuevos para el resumen
        public decimal CAL_5 { get; set; }
        public decimal CAL_6 { get; set; }
        public decimal CAL_7 { get; set; }
        public decimal CAL_8 { get; set; }
        public decimal CAL_9 { get; set; }
        public decimal CAL_10 { get; set; }
        public decimal CAL_11 { get; set; }
        public decimal CAL_12 { get; set; }
        public decimal CAL_14 { get; set; }
    }
}
