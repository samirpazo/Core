namespace SunExpert.SafetyHealthAtWork.Repository
{
    public static class SafetyHealthAtWorkContextFactory
    {


        public static SafetyHealthAtWorkContext GetContext()
        {
            return new SafetyHealthAtWorkContext();
        }
        public static SafetyHealthAtWorkContext GetContext(string nameOrConnectionString)
        {
            return new SafetyHealthAtWorkContext(nameOrConnectionString);
        }
    }
}
