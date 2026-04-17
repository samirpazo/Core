using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageMaquilaDetailCE
    {
        public int PsdID { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public byte TypeLocation { get; set; }
        public string TypeLocationName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public int PsdQuantity { get; set; }
        public int PsdQuantityReal { get; set; }
        public byte SecStatus { get; set; }
        public byte PsdState { get; set; }
        public int UsrCreateID { get; set; }
        public int PseID { get; set; }
        public string PrdResponsibleName { get; set; }
        public string PrdResponsibleDocumentNumber { get; set; }
        public string FltCodSenasa { get; set; }
        public string FagName { get; set; }

    }
}
