namespace SunExpert.Quality.Repository
{
    public static class QualityContextFactory
    {
        public static QualityContext GetContext()
        {
            return new QualityContext();
        }
        public static QualityContext GetContext(string nameOrConnectionString)
        {
            return new QualityContext(nameOrConnectionString);
        }
    }
}
