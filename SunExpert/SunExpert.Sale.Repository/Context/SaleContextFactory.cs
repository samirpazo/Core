namespace SunExpert.Sale.Repository.Context
{
    public class SaleContextFactory
    {
        public static SaleContext GetContext()
        {
            return new SaleContext();
        }
        public static SaleContext GetContext(string nameOrConnectionString)
        {
            return new SaleContext(nameOrConnectionString);
        }
    }
}
