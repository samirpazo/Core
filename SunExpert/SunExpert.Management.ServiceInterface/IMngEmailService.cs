using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        bool SendWebFormEmail(string subject, string bodyMail, string emailTo, string attachmentBytes = null, string nameFile = null);
    }
}
