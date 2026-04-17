namespace SunExpert.FrozenProduction.Repository
{
    public static class FrozenProductionContextFactory
    {
        public static FrozenProductionContext GetContext()
        {
            return new FrozenProductionContext();
        }
        public static FrozenProductionContext GetContext(string nameOrConnectionString)
        {
            return new FrozenProductionContext(nameOrConnectionString);
        }
    }
}
