using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SunExpert.Security.Domain
{
    [Table("SecSignatureCircuit")]
    public class SecSignatureCircuit
    {
        [Key]
        public int SciID { get; set; }
        public string SciName { get; set; }
        public string SciCode { get; set; }
        public int SciStatus { get; set; } // 1: Pending, 2: InProgress, 3: Completed
        public int SciCurrentStep { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SciDate { get; set; }
        public DateTime? SciUpdateDate { get; set; }

        [NotMapped]
        public List<SecSignatureCircuitSigner> Signers { get; set; }
        [NotMapped]
        public List<SecSignatureCircuitDocument> Documents { get; set; }
    }

    [Table("SecSignatureCircuitSigner")]
    public class SecSignatureCircuitSigner
    {
        [Key]
        public int ScsID { get; set; }
        public int SciID { get; set; }
        public int UsrID { get; set; }
        public int ScsOrder { get; set; }
        public int ScsStatus { get; set; } // 0: Pending, 1: Signed
        public DateTime? ScsSignedDate { get; set; }
        
        [NotMapped]
        public string UsrName { get; set; } // Para mostrar nombre en frontend
        [NotMapped]
        public string UsrDni { get; set; }
    }

    [Table("SecSignatureCircuitDocument")]
    public class SecSignatureCircuitDocument
    {
        [Key]
        public int ScdID { get; set; }
        public int SciID { get; set; }
        public string ScdOriginalName { get; set; }
        public string ScdCurrentName { get; set; }
        public int ScdOrder { get; set; }
    }
}
