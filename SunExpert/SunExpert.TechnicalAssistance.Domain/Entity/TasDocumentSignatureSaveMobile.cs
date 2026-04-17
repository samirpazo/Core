using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasDocumentSignatureSaveMobile
    {
        public int DtsID { get; set; }
        public byte TypeDocumentSignature { get; set; }
        public string SignatureBase64 { get; set; }
        public byte? SignatureStatus { get; set; }
        public DateTime SignatureDate { get; set; }
        public int page { get; set; }
        public float x_norm { get; set; }
        public float y_norm { get; set; }
        public float width_norm { get; set; }
        public float height_norm { get; set; }
        public float pdf_width { get; set; }
        public float pdf_height { get; set; }
        public float view_width { get; set; }
        public float view_height { get; set; }
        public string FilePath { get; set; }


    }
}
