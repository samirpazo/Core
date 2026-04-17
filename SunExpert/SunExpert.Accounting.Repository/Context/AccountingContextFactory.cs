namespace SunExpert.Accounting.Repository
{
    public static class AccountingContextFactory
    {
        public static AccountingContext GetContext()
        {
            return new AccountingContext();
        }
        public static AccountingContext GetContext(string nameOrConnectionString)
        {
            return new AccountingContext(nameOrConnectionString);
        }
    }
}
