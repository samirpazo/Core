namespace Sunexpert.Treasury.Repository
{
    public static class TreasuryContextFactory
    {
        public static TreasuryContext GetContext()
        {
            return new TreasuryContext();
        }
        public static TreasuryContext GetContext(string nameOrConnectionString)
        {
            return new TreasuryContext(nameOrConnectionString);
        }
    }
}
