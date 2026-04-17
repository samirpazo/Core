namespace SunExpert.HelpDesk.Repository
{
    public static class HelpDeskContextFactory
    {
        public static HelpDeskContext GetContext()
        {
            return new HelpDeskContext();
        }

        public static HelpDeskContext GetContext(string nameOrConnectionString)
        {
            return new HelpDeskContext(nameOrConnectionString);
        }
    }
}
