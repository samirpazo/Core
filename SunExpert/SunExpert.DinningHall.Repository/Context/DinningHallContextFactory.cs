namespace SunExpert.DinningHall.Repository
{
    public static class DinningHallContextFactory
    {
        public static DinningHallContext GetContext()
        {
            return new DinningHallContext();
        }
        public static DinningHallContext GetContext(string nameOrConnectionString)
        {
            return new DinningHallContext(nameOrConnectionString);
        }
    }
}
