using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasDocumentSignatureListMobileCE
    {
        public int DtsID { get; set; }
        public string TypeFileProcessName { get; set; }
        public string FileName { get; set; }
        public DateTime? IssueDate { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public byte? TypeDocumentSignature { get; set; }
        public string SignatureBase64 { get; set; }
        public byte? SignatureStatus { get; set; }
        public DateTime? SignatureDate { get; set; }
        public string UsrName { get; set; }
        public string AreNameUser { get; set; }
        public string PstNameUser { get; set; }
        public byte? ElectronicSignature { get; set; }


    }
}
