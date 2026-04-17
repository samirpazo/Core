namespace SunExpert.Management.Repository
{
    public static class ManagementContextFactory
    {
        public static ManagementContext GetContext()
        {
            return new ManagementContext();
        }
        public static ManagementContext GetContext(string nameOrConnectionString)
        {
            return new ManagementContext(nameOrConnectionString);
        }

    }
}
