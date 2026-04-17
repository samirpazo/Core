using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Request
{
    public class HmnPublicRecruitmentPublicSaveRequest
    {
        public HmnPublicRecruitment Item { get; set; }
        public string RecaptchaToken { get; set; }
    }
}
