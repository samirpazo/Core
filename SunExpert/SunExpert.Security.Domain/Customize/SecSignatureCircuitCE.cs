using System;
using System.Collections.Generic;

namespace SunExpert.Security.Domain.Customize
{
    public class SecSignatureCircuitCE
    {
        public int SciID { get; set; }
        public string SciName { get; set; }
        public string SciCode { get; set; }
        public int SciStatus { get; set; }
        public int SciCurrentStep { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SciDate { get; set; }
        
        public List<SecSignatureCircuitSignerCE> Signers { get; set; }
        public List<SecSignatureCircuitDocumentCE> Documents { get; set; }
    }

    public class SecSignatureCircuitSignerCE
    {
        public int ScsID { get; set; }
        public int SciID { get; set; }
        public int UsrID { get; set; }
        public int ScsOrder { get; set; }
        public int ScsStatus { get; set; }
        public string UsrName { get; set; }
        public string UsrDni { get; set; }
    }

    public class SecSignatureCircuitDocumentCE
    {
        public int ScdID { get; set; }
        public int SciID { get; set; }
        public string ScdOriginalName { get; set; }
        public string ScdCurrentName { get; set; }
    }
}
