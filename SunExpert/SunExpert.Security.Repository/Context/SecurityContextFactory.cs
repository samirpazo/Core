

namespace SunExpert.Security.Repository
{
    public static class SecurityContextFactory
    {

        public static SecurityContext GetContext()
        {
            return new SecurityContext();
        }
        public static SecurityContext GetContext(string nameOrConnectionString)
        {
            return new SecurityContext(nameOrConnectionString);
        }
    }
}
