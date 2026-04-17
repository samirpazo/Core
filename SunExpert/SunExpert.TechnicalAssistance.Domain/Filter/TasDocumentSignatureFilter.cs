using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasDocumentSignatureFilter
    {

        public int? DtsID { get; set; }
        public int? AreID { get; set; }
        public int? CtrID { get; set; }
        public int? CtmID { get; set; }
        public int? PstID { get; set; }
        public int? PrsID { get; set; }
        public string DocumentNumber { get; set; }
        public string FileName { get; set; }
        public byte? TypeFileProcess { get; set; }
        public byte? TypeDocumentSignature { get; set; }
        public string SignatureBase64 { get; set; }
        public byte? SignatureStatus { get; set; }
        public DateTime? SignatureDate { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
