namespace SunExpert.ExternalTrade.Repository
{
    public class ExternalTradeContextFactory
    {
        public static ExternalTradeContext GetContext()
        {
            return new ExternalTradeContext();
        }
        public static ExternalTradeContext GetContext(string nameOrConnectionString)
        {
            return new ExternalTradeContext(nameOrConnectionString);
        }
    }
}
