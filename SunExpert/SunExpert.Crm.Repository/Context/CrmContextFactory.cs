namespace SunExpert.Crm.Repository
{
    public static class CrmContextFactory
    {
        public static CrmContext GetContext()
        {
            return new CrmContext();
        }
        public static CrmContext GetContext(string nameOrConnectionString)
        {
            return new CrmContext(nameOrConnectionString);
        }
    }
}
