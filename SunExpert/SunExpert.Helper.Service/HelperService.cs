using SunExpert.Helper.Repository;

namespace SunExpert.Management.Service
{
    public partial class HelperService
    {
        private HelperUoW GetUoWInstance()
        {
            return new HelperUoW();
        }
    }
}
