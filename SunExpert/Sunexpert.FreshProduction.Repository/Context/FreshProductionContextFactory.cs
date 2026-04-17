namespace Sunexpert.FreshProduction.Repository
{
    public static class FreshProductionContextFactory
    {
        public static FreshProductionContext GetContext()
        {
            return new FreshProductionContext();
        }
        public static FreshProductionContext GetContext(string nameOrConnectionString)
        {
            return new FreshProductionContext(nameOrConnectionString);
        }
    }
}
