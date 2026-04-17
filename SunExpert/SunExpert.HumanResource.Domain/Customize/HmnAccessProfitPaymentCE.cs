using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnAccessProfitPaymentCE
    {
        public int AcsID { get; set; }
        public string AppStand { get; set; }
        public byte? TypePayment { get; set; }
        public string AppPaycheck { get; set; }
        public string AppPayfile { get; set; }
        public DateTime? AppDate { get; set; }
        public String AppDocumentNumber { get; set; }
        public byte? AppStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string FullName { get; set; }
        public int? AreID { get; set; }

    }
}