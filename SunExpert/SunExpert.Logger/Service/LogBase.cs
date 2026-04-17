using System;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace SunExpert.Logger
{
    public abstract class LogBase
    {
        public abstract void Log(Exception ex);

        public int GetCurrentUserId(HttpContext httpContext)
        {
            if (!httpContext.User.Identity.IsAuthenticated)
                return -1;

            Claim claim = ((ClaimsIdentity)httpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == "SunExpertUsrID");

            if (claim == null)
                return -1;

            int currentUserId;

            if (!int.TryParse(claim.Value, out currentUserId))
                return -1;

            return currentUserId;
        }
    }
}
