using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Domain.Customize
{
    public class AttachmentFileCE
    {
        public byte[] attachmentBytes { get; set; }
        public string nameFile { get; set; }
    }

    public class GenEmailCE
    {
        public string bodyMail { get; set; }
        public string subject { get; set; }
        public string emailTo { get; set; }

        // Mantener compatibilidad con sistemas actuales (un solo archivo)
        public byte[] attachmentBytes { get; set; }
        public string nameFile { get; set; }

        // Nuevo campo para soportar múltiples archivos (AccessControlScreen doble foto)
        public List<AttachmentFileCE> attachments { get; set; }

    }
}
