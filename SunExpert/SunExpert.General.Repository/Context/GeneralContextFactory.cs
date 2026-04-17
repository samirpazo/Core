namespace SunExpert.General.Repository
{
    public static class GeneralContextFactory
    {
        public static GeneralContext GetContext()
        {
            return new GeneralContext();
        }
        public static GeneralContext GetContext(string nameOrConnectionString)
        {
            return new GeneralContext(nameOrConnectionString);
        }
    }
}
