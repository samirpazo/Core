namespace SunExpert.SupplyChain.Repository
{
    public static class SupplyChainContextFactory
    {
        public static SupplyChainContext GetContext()
        {
            return new SupplyChainContext();
        }
        public static SupplyChainContext GetContext(string nameOrConnectionString)
        {
            return new SupplyChainContext(nameOrConnectionString);
        }
    }
}
