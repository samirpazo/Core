using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLinesGroupCE
    {
        public int PlgID { get; set; }
        public int PlpID { get; set; }
        public string PlgName { get; set; }
        public string PlgLastName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int PrsID { get; set; }
        public int NtpID { get; set; }
        public int CtrID { get; set; }
        public byte PlgStatus { get; set; }
        public string PlgStatusN { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }



        public List<int> List { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeTurn { get; set; }
        public DateTime? PlpdateProcess { get; set; }




    }
}
