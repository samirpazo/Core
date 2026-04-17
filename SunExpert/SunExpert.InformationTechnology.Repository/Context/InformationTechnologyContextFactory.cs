namespace SunExpert.InformationTechnology.Repository
{
    public static class InformationTechnologyContextFactory
    {
        public static InformationTechnologyContext GetContext()
        {
            return new InformationTechnologyContext();
        }
        public static InformationTechnologyContext GetContext(string nameOrConnectionString)
        {
            return new InformationTechnologyContext(nameOrConnectionString);
        }
    }
}
