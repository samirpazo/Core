using SunExpert.Security.Repository;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        // ISecurityUoW _securityUoW;
        public SecurityService()
        {
            //    _securityUoW = securityUoW;
        }
        private ISecurityUoW GetUoWInstance()
        {
            return new SecurityUoW();
            //return _securityUoW;
        }
    }
}
