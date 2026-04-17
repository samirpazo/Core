using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageMaquilaDetail
    {
        public int PsdID { get; set; }
        public int FltID { get; set; }
        public int TypeLocation { get; set; }
        public int TypeCrop { get; set; }
        public int VrtID { get; set; }
        public int PsdQuantity { get; set; }
        public int PsdQuantityReal { get; set; }
        public int PseID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte PsdState { get; set; }
        public virtual TasProgrammingStorageMaquila TasProgrammingStorageMaquila { get; set; }
    }
}
