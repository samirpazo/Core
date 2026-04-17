using System;
using System.Collections.Generic;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Domain
{
    public class SecApplicationCollaboratorRegisterCE
    {
        public string PrsDocumentNumber { get; set; }
        public string NtpFullName { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }
        public int UsrExists { get; set; }
    }
}
