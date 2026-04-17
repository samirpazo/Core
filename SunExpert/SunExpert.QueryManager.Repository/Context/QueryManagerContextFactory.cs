namespace SunExpert.QueryManager.Repository
{
    public static class QueryManagerContextFactory
    {
        public static QueryManagerContext GetContext()
        {
            return new QueryManagerContext();
        }

        public static QueryManagerContext GetContext(string nameOrConnectionString)
        {
            return new QueryManagerContext(nameOrConnectionString);
        }
    }
}
