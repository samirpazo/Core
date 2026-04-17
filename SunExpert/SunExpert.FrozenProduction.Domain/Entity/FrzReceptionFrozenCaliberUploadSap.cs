using Sunexpert.FreshProduction.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzReceptionFrozenCaliberUploadSap
    {
        [Key]
        public int RfcID  { get; set; }  // Primary Key
        public int RfsID { get; set; }
        public int CtgID { get; set; }
        public int RcfID { get; set; }
        public int? QltID { get; set; }  // Nullable
        public int DctgID { get; set; }
        public byte TypeCaliber { get; set; } // TINYINT en SQL → byte en C#
        public string DctgDescription { get; set; }  // VARCHAR(255) en SQL → string en C#
        public decimal? RfcQuantityKg { get; set; } // DECIMAL(14,6) → decimal
        public decimal? RfcQuantityDevolutionByPayKg { get; set; } // DECIMAL(14,6) → decimal
        public decimal? RfcQuantityAcceptableKg { get; set; } // DECIMAL(14,6) → decimal
        public byte? SecStatus { get; set; } // TINYINT en SQL → byte en C#
        public int UsrCreateID { get; set; }       
        public int UsrUpdateID { get; set; } // Permitimos null
        public virtual FrzReceptionFrozenUploadSap FrzReceptionFrozenUploadSap { get; set; }

    }
}
